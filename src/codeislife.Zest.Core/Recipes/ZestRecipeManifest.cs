using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// <c>*.zest.json</c> recipe karşılığı — baseline içerik/tema uygulaması; marketplace değil.
/// </summary>
public sealed class ZestRecipeManifest
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("steps")]
    public IReadOnlyList<ZestRecipeStep> Steps { get; init; } = [];
}
