using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfCatalogEntryRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : ICatalogEntryRepository
{
    public async Task<CatalogEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CatalogEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<CatalogEntry?> GetBySlugAsync(
        string contentTypeAlias,
        string slug,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        var alias = ContentTypeDefinition.NormalizeAlias(contentTypeAlias);
        var normalizedSlug = CatalogEntry.NormalizeSlug(slug);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CatalogEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(
                e => e.ContentTypeAlias == alias && e.Slug == normalizedSlug,
                cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<CatalogEntry>> ListAsync(
        string? contentTypeAlias = null,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var query = db.CatalogEntries.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(contentTypeAlias))
        {
            var alias = ContentTypeDefinition.NormalizeAlias(contentTypeAlias);
            query = query.Where(e => e.ContentTypeAlias == alias);
        }

        if (publishedOnly)
            query = query.Where(e => e.IsPublished);

        var records = await query.ToListAsync(cancellationToken).ConfigureAwait(false);
        return records
            .OrderByDescending(e => e.UpdatedAtUtc)
            .ThenBy(e => e.Title, StringComparer.OrdinalIgnoreCase)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(CatalogEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.CatalogEntries.AnyAsync(e => e.Id == entry.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Catalog entry '{entry.Id}' already exists.");

        var clash = await db.CatalogEntries
            .AnyAsync(
                e => e.ContentTypeAlias == entry.ContentTypeAlias && e.Slug == entry.Slug,
                cancellationToken)
            .ConfigureAwait(false);
        if (clash)
            throw new InvalidOperationException(
                $"Catalog slug '{entry.Slug}' already exists for '{entry.ContentTypeAlias}'.");

        db.CatalogEntries.Add(PersistenceMapper.ToRecord(entry));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(CatalogEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var record = await db.CatalogEntries
            .FirstOrDefaultAsync(e => e.Id == entry.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Catalog entry '{entry.Id}' was not found.");

        var clash = await db.CatalogEntries
            .AnyAsync(
                e => e.ContentTypeAlias == entry.ContentTypeAlias
                     && e.Slug == entry.Slug
                     && e.Id != entry.Id,
                cancellationToken)
            .ConfigureAwait(false);
        if (clash)
            throw new InvalidOperationException(
                $"Catalog slug '{entry.Slug}' already exists for '{entry.ContentTypeAlias}'.");

        PersistenceMapper.CopyToRecord(entry, record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CatalogEntries
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
            return;

        db.CatalogEntries.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
