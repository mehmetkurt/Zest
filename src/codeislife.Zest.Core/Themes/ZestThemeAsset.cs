using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Tema asset girişi — Public host head/body’ye bağlanır.
/// </summary>
public sealed class ZestThemeAsset
{
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    [JsonPropertyName("kind")]
    public ZestThemeAssetKind Kind { get; init; } = ZestThemeAssetKind.Css;
}
