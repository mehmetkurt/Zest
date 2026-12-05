using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Global pane/region assignment — tema zone'larına widget atama (Content hariç; canvas birincil).
/// Theme marketplace yok.
/// </summary>
[Area("Admin")]
[Route("admin/panes")]
[Authorize(Policy = ZestAuthPolicies.CanManagePanes)]
public sealed class PanesController(
    IPaneRegionAssignmentStore store,
    IZestThemeRegistry themes,
    IWidgetStrategyRegistry widgets,
    IWidgetEnablementStore enablement) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Bölge atamaları";
        ViewData["Nav"] = "panes";

        var theme = themes.GetActiveTheme();
        var assignments = await store.ListAsync(cancellationToken).ConfigureAwait(false);
        var model = new PaneAdminViewModel
        {
            ThemeId = theme.Manifest.Id,
            ThemeVersion = theme.Manifest.Version,
            Zones = theme.Manifest.Zones
                .Where(z => z.Role != ZestThemeZoneRole.Content)
                .ToList(),
            WidgetTypes = widgets.Types
                .Where(enablement.IsEnabled)
                .ToArray(),
            WidgetPlacements = widgets.Strategies
                .Where(s => enablement.IsEnabled(s.WidgetType))
                .Select(s => new PaneWidgetPlacementRow
                {
                    Type = s.WidgetType,
                    AllowInAreas = s.Manifest.AllowInAreas?.ToArray() ?? ["*"]
                })
                .ToArray(),
            Assignments = assignments
        };
        return View(model);
    }

    [HttpPost("assign")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(
        string zoneId,
        string widgetType,
        string? configJson,
        int sortOrder = 0,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(zoneId) || string.IsNullOrWhiteSpace(widgetType))
        {
            TempData["Error"] = "Zone ve widget tipi gerekli.";
            return RedirectToAction(nameof(Index));
        }

        if (!enablement.IsEnabled(widgetType))
        {
            TempData["Error"] = $"Widget devre dışı: {widgetType.Trim()}";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var created = await store.AssignAsync(
                    new PaneAssignmentInput
                    {
                        ZoneId = zoneId,
                        WidgetType = widgetType,
                        ConfigJson = string.IsNullOrWhiteSpace(configJson)
                            ? BuildDefaultConfig(widgetType)
                            : configJson,
                        SortOrder = sortOrder
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Atama kaydedildi: {created.ZoneId} → {created.WidgetType}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("remove/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        await store.RemoveAsync(id, cancellationToken).ConfigureAwait(false);
        TempData["Message"] = "Atama kaldırıldı.";
        return RedirectToAction(nameof(Index));
    }

    private static string? BuildDefaultConfig(string widgetType) =>
        widgetType.Trim().ToLowerInvariant() switch
        {
            "heading" => "{\"text\":\"Pane başlık\"}",
            "text" => "{\"text\":\"Pane metni\"}",
            "callout" => "{\"title\":\"Pane\",\"text\":\"Global region\"}",
            _ => null
        };
}

/// <summary>Admin pane assignment view modeli.</summary>
public sealed class PaneAdminViewModel
{
    public required string ThemeId { get; init; }
    public required string ThemeVersion { get; init; }
    public required IReadOnlyList<ZestThemeZone> Zones { get; init; }
    public required IReadOnlyList<string> WidgetTypes { get; init; }
    public required IReadOnlyList<PaneWidgetPlacementRow> WidgetPlacements { get; init; }
    public required IReadOnlyList<PaneAssignmentDocument> Assignments { get; init; }
}

public sealed class PaneWidgetPlacementRow
{
    public required string Type { get; init; }
    public required IReadOnlyList<string> AllowInAreas { get; init; }
}
