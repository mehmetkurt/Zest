using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfFormDefinitionRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IFormDefinitionRepository
{
    public async Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.FormDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<FormDefinition?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = FormDefinition.NormalizeSlug(slug);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.FormDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Slug == normalized, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<FormDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.FormDefinitions
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        // SQLite: DateTimeOffset ORDER BY desteklenmez — istemci tarafı sıralama
        return records
            .OrderByDescending(f => f.UpdatedAtUtc)
            .ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.FormDefinitions.AnyAsync(f => f.Id == definition.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Form definition '{definition.Id}' already exists.");

        if (await db.FormDefinitions.AnyAsync(f => f.Slug == definition.Slug, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Form slug '{definition.Slug}' already exists.");

        db.FormDefinitions.Add(PersistenceMapper.ToRecord(definition));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var record = await db.FormDefinitions
            .FirstOrDefaultAsync(f => f.Id == definition.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Form definition '{definition.Id}' was not found.");

        var slugClash = await db.FormDefinitions
            .AnyAsync(f => f.Slug == definition.Slug && f.Id != definition.Id, cancellationToken)
            .ConfigureAwait(false);
        if (slugClash)
            throw new InvalidOperationException($"Form slug '{definition.Slug}' already exists.");

        PersistenceMapper.CopyToRecord(definition, record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.FormDefinitions
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
            return;

        db.FormDefinitions.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
