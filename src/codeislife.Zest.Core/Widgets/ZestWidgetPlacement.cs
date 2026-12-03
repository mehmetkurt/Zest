using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Widget placement kuralları — <c>allowedParents</c> / <c>allowInAreas</c>.
/// <c>null</c> = kısıtsız (geriye uyumlu). Marketplace / Theme.Forge OUT.
/// </summary>
public static class ZestWidgetPlacement
{
    /// <summary>Herhangi bir parent / area joker.</summary>
    public const string Any = "*";

    /// <summary>Canvas hücre kökü (widget parent yok).</summary>
    public const string CellRoot = "__cell__";

    public const string AreaHeader = "header";
    public const string AreaContent = "content";
    public const string AreaFooter = "footer";
    public const string AreaPane = "pane";

    public static string AreaName(ZestThemeZoneRole role) =>
        role switch
        {
            ZestThemeZoneRole.Header => AreaHeader,
            ZestThemeZoneRole.Content => AreaContent,
            ZestThemeZoneRole.Footer => AreaFooter,
            ZestThemeZoneRole.Pane => AreaPane,
            _ => AreaPane
        };

    /// <summary>
    /// Area izni. Manifest <c>allowInAreas</c> null → true.
    /// Liste boş → hiçbir area (kasıtlı kilit). Aksi halde area veya <see cref="Any"/>.
    /// </summary>
    public static bool AllowsArea(ZestWidgetManifest? manifest, string area)
    {
        if (manifest?.AllowInAreas is null)
            return true;

        if (string.IsNullOrWhiteSpace(area))
            return false;

        var normalized = area.Trim().ToLowerInvariant();
        return manifest.AllowInAreas.Any(a =>
            string.Equals(a, Any, StringComparison.Ordinal)
            || string.Equals(a?.Trim(), normalized, StringComparison.OrdinalIgnoreCase));
    }

    public static bool AllowsArea(ZestWidgetManifest? manifest, ZestThemeZoneRole role) =>
        AllowsArea(manifest, AreaName(role));

    /// <summary>
    /// Parent izni. <paramref name="parentWidgetType"/> null/boş → hücre kökü.
    /// Manifest <c>allowedParents</c> null → true.
    /// Liste boş → yalnızca hücre kökü.
    /// Aksi halde parent tip veya <see cref="Any"/> / <see cref="CellRoot"/>.
    /// </summary>
    public static bool AllowsParent(ZestWidgetManifest? manifest, string? parentWidgetType)
    {
        if (manifest?.AllowedParents is null)
            return true;

        var isCell = string.IsNullOrWhiteSpace(parentWidgetType);
        if (manifest.AllowedParents.Count == 0)
            return isCell;

        if (manifest.AllowedParents.Any(p => string.Equals(p, Any, StringComparison.Ordinal)))
            return true;

        if (isCell)
        {
            return manifest.AllowedParents.Any(p =>
                string.Equals(p, CellRoot, StringComparison.OrdinalIgnoreCase));
        }

        var parent = parentWidgetType!.Trim();
        return manifest.AllowedParents.Any(p =>
            string.Equals(p?.Trim(), parent, StringComparison.OrdinalIgnoreCase));
    }

    public static string DescribeDenial(ZestWidgetManifest manifest, string reason) =>
        $"Widget '{manifest.Id}' placement reddedildi: {reason}";
}
