using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Studio;

/// <summary>A5 Relation picker satırı — value genelde slug.</summary>
public sealed class StudioRelationLookupItemDocument
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("value")]
    public required string Value { get; init; }

    [JsonPropertyName("secondary")]
    public string? Secondary { get; init; }

    [JsonPropertyName("kind")]
    public required string Kind { get; init; }
}
