using System.Text.Json.Serialization;
using codeislife.Zest.Core.Assets;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// <c>zest.theme.json</c> karşılığı — zones/panes + ortak <see cref="ZestAssetDocument"/> asset girişi.
/// </summary>
public sealed class ZestThemeManifest
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("requiresZest")]
    public string RequiresZest { get; init; } = ">=0.1.0";

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("zones")]
    public IReadOnlyList<ZestThemeZone> Zones { get; init; } =
    [
        new() { Id = "Header", DisplayName = "Header", Role = ZestThemeZoneRole.Header },
        new() { Id = "Content", DisplayName = "Content", Role = ZestThemeZoneRole.Content },
        new() { Id = "Footer", DisplayName = "Footer", Role = ZestThemeZoneRole.Footer }
    ];

    /// <summary>Tema asset’leri — Module/Widget ile aynı DTO; eksik surface → public.</summary>
    [JsonPropertyName("assets")]
    [JsonConverter(typeof(ZestAssetDocumentListConverter))]
    public IReadOnlyList<ZestAssetDocument> Assets { get; init; } = [];

    /// <summary>Zone id listesi (kısa bakış / geriye uyumlu teşhis).</summary>
    [JsonIgnore]
    public IReadOnlyList<string> ZoneIds => Zones.Select(z => z.Id).ToArray();
}
