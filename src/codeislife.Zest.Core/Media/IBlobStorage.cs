namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya blob adaptörü iskeleti (Ghost/Squidex ruhu) — MVP no-op implementasyon bekler.
/// </summary>
public interface IBlobStorage
{
    Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default);

    Task WriteAsync(string path, Stream content, CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken = default);
}
