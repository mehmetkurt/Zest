namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya kütüphanesi — metadata + blob koordinasyonu (transform yok).
/// </summary>
public interface IMediaLibrary
{
    Task<IReadOnlyList<MediaAssetDocument>> ListAsync(CancellationToken cancellationToken = default);

    Task<MediaAssetDocument?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<MediaAssetDocument> UploadAsync(
        string fileName,
        string contentType,
        Stream content,
        string? title = null,
        string? altText = null,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Stream?> OpenContentAsync(Guid id, CancellationToken cancellationToken = default);
}
