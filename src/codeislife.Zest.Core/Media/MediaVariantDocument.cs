namespace codeislife.Zest.Core.Media;

/// <summary>Üretilmiş görsel varyant meta verisi (blob path + içerik URL).</summary>
public sealed class MediaVariantDocument
{
    public required string Name { get; init; }
    public required string ContentType { get; init; }
    public required long SizeBytes { get; init; }
    public required string BlobPath { get; init; }
    public required string ContentUrl { get; init; }
}
