using codeislife.Zest.Domain.Media;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfMediaAssetRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IMediaAssetRepository
{
    public async Task<MediaAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.MediaAssets
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<MediaAsset>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.MediaAssets
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        // SQLite: DateTimeOffset ORDER BY desteklenmez — istemci tarafı sıralama
        return records
            .OrderByDescending(a => a.CreatedAtUtc)
            .ThenBy(a => a.FileName, StringComparer.OrdinalIgnoreCase)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(MediaAsset asset, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(asset);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.MediaAssets.AnyAsync(a => a.Id == asset.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Media asset '{asset.Id}' already exists.");

        db.MediaAssets.Add(PersistenceMapper.ToRecord(asset));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.MediaAssets
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
            return;

        db.MediaAssets.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
