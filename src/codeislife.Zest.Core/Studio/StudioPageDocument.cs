using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Studio;

/// <summary>Sayfa Studio descriptor — draft hydrate yanında şema ağacı.</summary>
public sealed class StudioPageDocument
{
    [JsonPropertyName("pageId")]
    public Guid PageId { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; init; } = string.Empty;

    [JsonPropertyName("studioActive")]
    public bool StudioActive { get; init; }

    /// <summary>Kök Area düğümleri (content birincil).</summary>
    [JsonPropertyName("areas")]
    public IReadOnlyList<StudioElementDocument> Areas { get; init; } = [];
}
