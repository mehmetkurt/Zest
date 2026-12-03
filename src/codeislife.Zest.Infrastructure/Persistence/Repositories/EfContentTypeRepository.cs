using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfContentTypeRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IContentTypeRepository
{
    public async Task<ContentTypeDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.ContentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<ContentTypeDefinition?> GetByAliasAsync(
        string alias,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        var normalized = ContentTypeDefinition.NormalizeAlias(alias);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.ContentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Alias == normalized, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<ContentTypeDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.ContentTypes
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // SQLite: DateTimeOffset ORDER BY desteklenmez — istemci tarafı sıralama
        return records
            .OrderBy(c => c.Alias, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.ContentTypes.AnyAsync(c => c.Id == definition.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Content type '{definition.Id}' already exists.");

        if (await db.ContentTypes.AnyAsync(c => c.Alias == definition.Alias, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Content type alias '{definition.Alias}' already exists.");

        db.ContentTypes.Add(PersistenceMapper.ToRecord(definition));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var record = await db.ContentTypes
            .FirstOrDefaultAsync(c => c.Id == definition.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Content type '{definition.Id}' was not found.");

        var aliasClash = await db.ContentTypes
            .AnyAsync(c => c.Alias == definition.Alias && c.Id != definition.Id, cancellationToken)
            .ConfigureAwait(false);
        if (aliasClash)
            throw new InvalidOperationException($"Content type alias '{definition.Alias}' already exists.");

        PersistenceMapper.CopyToRecord(definition, record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.ContentTypes
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
            return;

        if (record.IsSystem)
            throw new InvalidOperationException($"System content type '{record.Alias}' cannot be deleted.");

        db.ContentTypes.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
