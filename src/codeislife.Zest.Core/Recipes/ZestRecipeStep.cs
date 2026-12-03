using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// Recipe adımı — <c>theme</c> | <c>panes</c> | <c>content</c>.
/// </summary>
public sealed class ZestRecipeStep
{
    /// <summary>Adım türü: <c>theme</c> | <c>panes</c> | <c>content</c>.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary><c>theme</c> adımı: aktifleştirilecek tema id.</summary>
    [JsonPropertyName("themeId")]
    public string? ThemeId { get; init; }

    /// <summary><c>content</c> adımı: home live sayfa seed’i (geriye uyum).</summary>
    [JsonPropertyName("ensureHome")]
    public bool EnsureHome { get; init; }

    /// <summary><c>panes</c> adımı: Header/Footer/FloatingContact vb. zone atamaları.</summary>
    [JsonPropertyName("assignments")]
    public IReadOnlyList<ZestRecipePaneAssignment>? Assignments { get; init; }

    /// <summary><c>content</c> adımı: canvas stub sayfalar (upsert + publish).</summary>
    [JsonPropertyName("pages")]
    public IReadOnlyList<ZestRecipePageSeed>? Pages { get; init; }
}
