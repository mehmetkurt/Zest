using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Core.Studio;

/// <summary>
/// B5 — Layout Area ↔ tema zone / pane assignment köprüsü.
/// Content Area canvas draft’tır; Header/Footer/Pane <see cref="IPaneRegionAssignmentStore"/> ile dolar.
/// </summary>
public static class StudioAreaBridge
{
    public static ZestThemeZoneRole? RoleForLayoutArea(string layoutArea) =>
        layoutArea.Trim().ToLowerInvariant() switch
        {
            ZestWidgetPlacement.AreaHeader => ZestThemeZoneRole.Header,
            ZestWidgetPlacement.AreaFooter => ZestThemeZoneRole.Footer,
            ZestWidgetPlacement.AreaPane => ZestThemeZoneRole.Pane,
            ZestWidgetPlacement.AreaContent => ZestThemeZoneRole.Content,
            _ => null
        };

    public static IReadOnlyList<ZestThemeZone> ZonesForLayoutArea(
        ZestThemeManifest theme,
        string layoutArea)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var role = RoleForLayoutArea(layoutArea);
        if (role is null || role == ZestThemeZoneRole.Content)
            return [];

        return theme.Zones.Where(z => z.Role == role.Value).ToArray();
    }

    /// <summary>
    /// Pane atamalarını Studio widget düğümlerine çevirir (Area children).
    /// Content zone ataması yok sayılır.
    /// </summary>
    public static IReadOnlyList<StudioElementDocument> MapPaneChildren(
        ZestThemeManifest theme,
        string layoutArea,
        IReadOnlyList<PaneAssignmentDocument> assignments)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(assignments);

        var zones = ZonesForLayoutArea(theme, layoutArea);
        if (zones.Count == 0)
            return [];

        var zoneIds = zones.Select(z => z.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var children = new List<StudioElementDocument>();
        var index = 0;

        foreach (var assignment in assignments
                     .Where(a => zoneIds.Contains(a.ZoneId))
                     .OrderBy(a => a.SortOrder)
                     .ThenBy(a => a.CreatedAtUtc))
        {
            var zone = zones.First(z =>
                string.Equals(z.Id, assignment.ZoneId, StringComparison.OrdinalIgnoreCase));
            children.Add(new StudioElementDocument
            {
                Kind = StudioElementKind.Widget,
                Id = $"pane-{assignment.Id:D}",
                Type = assignment.WidgetType,
                Path = $"{layoutArea}/zones/{zone.Id}/assignments[{index}]",
                Label = $"{zone.DisplayName ?? zone.Id}: {assignment.WidgetType}",
                Properties =
                [
                    new StudioPropertyFieldDocument
                    {
                        Key = "zoneId",
                        Label = "Zone",
                        Kind = ZestWidgetFieldKind.Text,
                        Group = "Pane",
                        Hint = zone.Id
                    },
                    new StudioPropertyFieldDocument
                    {
                        Key = "widgetType",
                        Label = "Widget",
                        Kind = ZestWidgetFieldKind.Text,
                        Group = "Pane",
                        Hint = assignment.WidgetType
                    }
                ],
                Placement = new StudioPlacementDocument
                {
                    AllowInAreas = [layoutArea],
                    AllowedParents = []
                },
                Children = null
            });
            index++;
        }

        return children;
    }
}
