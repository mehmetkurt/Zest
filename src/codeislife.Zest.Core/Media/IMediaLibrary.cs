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
    /// <paramref name="variant"/> null/original → kaynak blob; thumb/medium → üretilmiş WebP.
    /// Eksik varyantta desteklenen görseller için on-demand regenerate dener.
    /// </summary>
    Task<Stream?> OpenContentAsync(
        Guid id,
        string? variant = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Thumb/medium WebP varyantlarını yeniden üretir.
    /// <paramref name="force"/> false → yalnızca eksik olanlar; true → mevcutları silip hepsini yenile.
    /// Varlık yoksa null.
    /// </summary>
    Task<MediaAssetDocument?> RegenerateVariantsAsync(
        Guid id,
        bool force = false,
        CancellationToken cancellationToken = default);
}
