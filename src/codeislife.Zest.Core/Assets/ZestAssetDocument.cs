using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Ortak asset satırı — Module / Widget / Theme <c>assets[]</c> sözleşmesi.
/// <c>path</c> wwwroot göreli (veya tema geçişinde mutlak/URL); <c>surface</c> host filtresi.
/// </summary>
public sealed class ZestAssetDocument
{
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    [JsonPropertyName("kind")]
    public ZestAssetKind Kind { get; init; }

    /// <summary>
    /// Host yüzeyi. JSON’da yoksa loader <see cref="ZestAssetSurface.Public"/> varsayar (tema BC).
    /// </summary>
    [JsonPropertyName("surface")]
    public ZestAssetSurface Surface { get; init; } = ZestAssetSurface.Public;

    /// <summary>Inject sırası; varsayılan 0.</summary>
    [JsonPropertyName("order")]
    public int Order { get; init; }
}
