using System.Collections.Concurrent;
using codeislife.Zest.Domain.Media;

namespace codeislife.Zest.Modules.Media.Persistence;

/// <summary>In-memory MediaAsset store — EF sonraki faz.</summary>
public sealed class InMemoryMediaAssetRepository : IMediaAssetRepository
{
    private readonly ConcurrentDictionary<Guid, MediaAsset> _assets = new();

    public Task<MediaAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _assets.TryGetValue(id, out var asset);
        return Task.FromResult(asset);
    }

    public Task<IReadOnlyList<MediaAsset>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<MediaAsset> list = _assets.Values
            .OrderByDescending(a => a.CreatedAtUtc)
            .ThenBy(a => a.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(MediaAsset asset, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(asset);
        if (!_assets.TryAdd(asset.Id, asset))
            throw new InvalidOperationException($"Media asset '{asset.Id}' already exists.");
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _assets.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
