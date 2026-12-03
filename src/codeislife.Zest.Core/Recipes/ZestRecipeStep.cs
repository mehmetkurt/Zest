using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// Recipe adımı — <c>theme</c> (aktif tema) veya <c>content</c> (baseline seed bayrakları).
/// </summary>
public sealed class ZestRecipeStep
{
    /// <summary>Adım türü: <c>theme</c> | <c>content</c>.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary><c>theme</c> adımı: aktifleştirilecek tema id.</summary>
    [JsonPropertyName("themeId")]
    public string? ThemeId { get; init; }

    /// <summary><c>content</c> adımı: home live sayfa seed’i.</summary>
    [JsonPropertyName("ensureHome")]
    public bool EnsureHome { get; init; }
}
