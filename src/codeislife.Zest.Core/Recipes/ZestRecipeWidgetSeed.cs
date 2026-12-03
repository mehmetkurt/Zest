using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>Canvas widget seed — tip + opsiyonel config (obje veya JSON string).</summary>
public sealed class ZestRecipeWidgetSeed
{
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>Config obje — serialize edilerek <c>ConfigJson</c> olur.</summary>
    [JsonPropertyName("config")]
    public JsonElement Config { get; init; }

    /// <summary>Ham JSON string (config yoksa).</summary>
    [JsonPropertyName("configJson")]
    public string? ConfigJson { get; init; }

    public string ResolveConfigJson()
    {
        if (!string.IsNullOrWhiteSpace(ConfigJson))
            return ConfigJson.Trim();

        if (Config.ValueKind is not JsonValueKind.Undefined and not JsonValueKind.Null)
            return Config.GetRawText();

        return "{}";
    }
}
