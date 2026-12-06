using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Studio;

/// <summary>Widget yerleşim kısıtları — <see cref="Widgets.ZestWidgetPlacement"/> mirror.</summary>
public sealed class StudioPlacementDocument
{
    [JsonPropertyName("allowedParents")]
    public IReadOnlyList<string>? AllowedParents { get; init; }

    [JsonPropertyName("allowInAreas")]
    public IReadOnlyList<string>? AllowInAreas { get; init; }
}
