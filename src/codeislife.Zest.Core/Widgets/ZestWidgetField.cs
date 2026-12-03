using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>Widget config alanı — canvas settings drawer ile uyumlu.</summary>
public sealed class ZestWidgetField
{
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("kind")]
    public required ZestWidgetFieldKind Kind { get; init; }
}
