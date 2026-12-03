using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfDynamicPageRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IDynamicPageRepository
{
    public async Task<DynamicPage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.Pages
            .AsNoTracking()
            .Include(p => p.Revisions)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<DynamicPage?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = slug.Trim().ToLowerInvariant().Replace(' ', '-');

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.Pages
            .AsNoTracking()
            .Include(p => p.Revisions)
            .FirstOrDefaultAsync(p => p.Slug == normalized, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<DynamicPage>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.Pages
            .AsNoTracking()
            .Include(p => p.Revisions)
            .OrderBy(p => p.Title)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public async Task AddAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.Pages.AnyAsync(p => p.Id == page.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Page '{page.Id}' already exists.");

        if (await db.Pages.AnyAsync(p => p.Slug == page.Slug, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Page slug '{page.Slug}' already exists.");

        db.Pages.Add(PersistenceMapper.ToRecord(page));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var record = await db.Pages
            .Include(p => p.Revisions)
            .FirstOrDefaultAsync(p => p.Id == page.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Page '{page.Id}' was not found.");

        var slugClash = await db.Pages
            .AnyAsync(p => p.Slug == page.Slug && p.Id != page.Id, cancellationToken)
            .ConfigureAwait(false);
        if (slugClash)
            throw new InvalidOperationException($"Page slug '{page.Slug}' already exists.");

        var knownRevisionIds = record.Revisions.Select(r => r.Id).ToHashSet();
        PersistenceMapper.CopyToRecord(page, record);

        // Yeni revision satırları navigation Add ile bazen Modified sayılabiliyor;
        // INSERT için Explicit Added (Publish → PageRevision persist yolu).
        foreach (var revision in record.Revisions)
        {
            if (knownRevisionIds.Contains(revision.Id))
                continue;

            var entry = db.Entry(revision);
            if (entry.State != EntityState.Added)
                entry.State = EntityState.Added;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
