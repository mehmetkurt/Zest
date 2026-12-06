using System.Text.Json.Serialization;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Core.Studio;

/// <summary>Studio properties paneli alan tanımı (şema-driven).</summary>
public sealed class StudioPropertyFieldDocument
{
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("kind")]
    public required ZestWidgetFieldKind Kind { get; init; }

    [JsonPropertyName("options")]
    public IReadOnlyList<ZestWidgetFieldOption>? Options { get; init; }

    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonPropertyName("resetLabel")]
    public string? ResetLabel { get; init; }

    [JsonPropertyName("hint")]
    public string? Hint { get; init; }

    [JsonPropertyName("relation")]
    public string? Relation { get; init; }
}
