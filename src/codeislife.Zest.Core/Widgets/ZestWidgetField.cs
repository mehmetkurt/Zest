using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>Widget config alanı — Studio properties / canvas settings ile uyumlu.</summary>
public sealed class ZestWidgetField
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

    /// <summary>Relation/Related: hedef katalog veya model anahtarı (örn. product, page).</summary>
    [JsonPropertyName("relation")]
    public string? Relation { get; init; }
}

/// <summary>Select / align / icon seçenekleri.</summary>
public sealed class ZestWidgetFieldOption
{
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }
}
