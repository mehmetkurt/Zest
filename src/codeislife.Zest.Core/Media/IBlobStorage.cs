namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya blob adaptörü (Ghost/Squidex ruhu) — original + transform varyant baytları.
/// </summary>
public interface IBlobStorage
{
    Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default);

    Task WriteAsync(string path, Stream content, CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken = default);

    Task DeleteAsync(string path, CancellationToken cancellationToken = default);
}
