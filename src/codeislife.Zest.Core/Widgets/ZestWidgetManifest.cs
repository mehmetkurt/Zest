using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// <c>zest.widget.json</c> karşılığı — widget keşif / Public render / canvas registry sözleşmesi.
/// Marketplace yok.
/// </summary>
public sealed class ZestWidgetManifest
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("requiresZest")]
    public string RequiresZest { get; init; } = ">=0.1.0";

    [JsonPropertyName("defaultConfig")]
    public IReadOnlyDictionary<string, object?> DefaultConfig { get; init; } =
        new Dictionary<string, object?>();

    [JsonPropertyName("fields")]
    public IReadOnlyList<ZestWidgetField> Fields { get; init; } = [];
}
