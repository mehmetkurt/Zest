namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya transform kapısı — görsel resize/varyant üretimi (ImageSharp vb. adaptör).
/// </summary>
public interface IMediaTransformPipeline
{
    /// <summary>Bu içerik tipi için varyant üretilebilir mi?</summary>
    bool Supports(string contentType);

    /// <summary>
    /// Kaynak görüntüden varyant baytları üretir. Desteklenmeyen tipte boş liste.
    /// </summary>
    Task<IReadOnlyList<MediaTransformResult>> GenerateAsync(
        Stream source,
        string contentType,
        IReadOnlyList<MediaVariantSpec>? specs = null,
        CancellationToken cancellationToken = default);
}

/// <summary>Pipeline çıktısı — çağıran blob’a yazar ve stream’i dispose eder.</summary>
public sealed class MediaTransformResult : IAsyncDisposable, IDisposable
{
    public required string Variant { get; init; }
    public required string ContentType { get; init; }
    public required string FileExtension { get; init; }
    public required Stream Content { get; init; }
    public required long SizeBytes { get; init; }

    public void Dispose() => Content.Dispose();

    public ValueTask DisposeAsync() => Content.DisposeAsync();
}
