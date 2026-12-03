using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>Recipe <c>content</c> adımı — DynamicPage canvas stub (publish).</summary>
public sealed class ZestRecipePageSeed
{
    [JsonPropertyName("slug")]
    public required string Slug { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>Tek hücrede (span 12) sıralı widget’lar — Row/Cell stub.</summary>
    [JsonPropertyName("widgets")]
    public IReadOnlyList<ZestRecipeWidgetSeed> Widgets { get; init; } = [];
}
