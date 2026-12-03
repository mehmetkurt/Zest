namespace codeislife.Zest.Domain.Media;

/// <summary>MediaAsset kalıcılık sözleşmesi (EF sonraki faz).</summary>
public interface IMediaAssetRepository
{
    Task<MediaAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MediaAsset>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(MediaAsset asset, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
