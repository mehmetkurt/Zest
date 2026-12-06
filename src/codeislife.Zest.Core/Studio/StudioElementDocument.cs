using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Studio’da tanınan düzen düğümü — Odoo get_views ruhu; kalıcılık <c>DynamicPageDocument</c>’ta kalır.
/// </summary>
public sealed class StudioElementDocument
{
    [JsonPropertyName("kind")]
    public required StudioElementKind Kind { get; init; }

    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Widget type veya layout area adı (<c>content</c>, <c>header</c>, …).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("path")]
    public required string Path { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("config")]
    public JsonElement? Config { get; init; }

    [JsonPropertyName("properties")]
    public IReadOnlyList<StudioPropertyFieldDocument> Properties { get; init; } = [];

    [JsonPropertyName("placement")]
    public StudioPlacementDocument? Placement { get; init; }

    [JsonPropertyName("children")]
    public IReadOnlyList<StudioElementDocument>? Children { get; init; }
}
