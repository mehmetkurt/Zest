using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>Recipe <c>panes</c> adımı — zone’a widget ataması (Content zone yasak).</summary>
public sealed class ZestRecipePaneAssignment
{
    [JsonPropertyName("zoneId")]
    public required string ZoneId { get; init; }

    [JsonPropertyName("widgetType")]
    public required string WidgetType { get; init; }

    [JsonPropertyName("configJson")]
    public string? ConfigJson { get; init; }

    [JsonPropertyName("sortOrder")]
    public int SortOrder { get; init; }
}
