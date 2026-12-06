using System.Text.Json.Serialization;
using codeislife.Zest.Core.Assets;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// <c>zest.widget.json</c> karşılığı — widget keşif / Public render / canvas registry sözleşmesi.
/// Marketplace yok. Opsiyonel <see cref="Assets"/> Module ile aynı şema.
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

    /// <summary>
    /// İzin verilen parent widget tipleri. <c>null</c> = kısıtsız.
    /// Boş dizi = yalnızca canvas hücre kökü. <c>*</c> = her parent; <c>__cell__</c> = kök.
    /// </summary>
    [JsonPropertyName("allowedParents")]
    public IReadOnlyList<string>? AllowedParents { get; init; }

    /// <summary>
    /// İzin verilen tema area’ları (<c>header</c>/<c>content</c>/<c>footer</c>/<c>pane</c>).
    /// <c>null</c> = kısıtsız. Canvas gövde = <c>content</c>.
    /// </summary>
    [JsonPropertyName("allowInAreas")]
    public IReadOnlyList<string>? AllowInAreas { get; init; }

    /// <summary>
    /// Widget paket asset’leri — Module ile özdeş <c>assets[]</c> şeması (çoğunluk public).
    /// </summary>
    [JsonPropertyName("assets")]
    [JsonConverter(typeof(ZestAssetDocumentListConverter))]
    public IReadOnlyList<ZestAssetDocument> Assets { get; init; } = [];
}
