namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya kütüphanesi — metadata + blob + transform/varyant pipeline.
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

    /// <summary>
    /// Orijinal veya adlandırılmış varyant içeriğini açar.
    /// <paramref name="variant"/> null/original → kaynak blob; thumb/medium → üretilmiş JPEG.
    /// </summary>
    Task<Stream?> OpenContentAsync(
        Guid id,
        string? variant = null,
        CancellationToken cancellationToken = default);
}
