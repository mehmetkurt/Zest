using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Tema zone/pane tanımı — layout yuvası; iş mantığı taşımaz.
/// </summary>
public sealed class ZestThemeZone
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonPropertyName("role")]
    public ZestThemeZoneRole Role { get; init; } = ZestThemeZoneRole.Pane;
}
