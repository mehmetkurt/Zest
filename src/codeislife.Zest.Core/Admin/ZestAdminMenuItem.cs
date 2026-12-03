using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Admin;

/// <summary>
/// Headless Admin menü katkısı — <c>zest.module.json</c> <c>adminMenu</c> veya
/// <see cref="IZestAdminMenuContributor"/>. Marketplace / drag-drop builder OUT.
/// </summary>
public sealed class ZestAdminMenuItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>
    /// Absolute Admin path. Boş → yalnızca grup başlığı (link yok; çocuklar <see cref="ParentId"/> ile bağlanır).
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; init; } = "";

    /// <summary>ViewData["Nav"] ile eşleşen birincil anahtar.</summary>
    [JsonPropertyName("navKey")]
    public string NavKey { get; init; } = "";

    /// <summary>Ek aktif Nav anahtarları (ör. forms + forms-inbox).</summary>
    [JsonPropertyName("activeWhen")]
    public IReadOnlyList<string> ActiveWhen { get; init; } = [];

    [JsonPropertyName("section")]
    public string Section { get; init; } = ZestAdminMenuSections.Main;

    [JsonPropertyName("order")]
    public int Order { get; init; }

    /// <summary>
    /// Capability (<see cref="Auth.ZestPermissions"/>). Boş/null → her oturumda görünür.
    /// </summary>
    [JsonPropertyName("permission")]
    public string? Permission { get; init; }

    /// <summary>
    /// Üst menü <see cref="Id"/>. Boş/null → section kökü. Eksik parent → kök gibi davranır.
    /// </summary>
    [JsonPropertyName("parentId")]
    public string? ParentId { get; init; }

    /// <summary>
    /// Opsiyonel ikon anahtarı (CSS <c>zest-nav-icon--{icon}</c>). Marketplace ikon seti OUT.
    /// </summary>
    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    public bool HasHref => !string.IsNullOrWhiteSpace(Href);

    public bool IsActive(string? currentNav)
    {
        if (string.IsNullOrWhiteSpace(currentNav))
            return false;

        if (!string.IsNullOrWhiteSpace(NavKey)
            && string.Equals(NavKey, currentNav, StringComparison.OrdinalIgnoreCase))
            return true;

        foreach (var key in ActiveWhen)
        {
            if (string.Equals(key, currentNav, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
