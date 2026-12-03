using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Ayarlar — tema listesi/aktivasyon + widget paket enable/disable.
/// Theme/widget marketplace yok; registry yüzeyi.
/// </summary>
[Area("Admin")]
[Route("admin/settings")]
[Authorize(Policy = ZestAuthPolicies.CanManageSettings)]
public sealed class SettingsController(
    IZestThemeRegistry themes,
    IWidgetStrategyRegistry widgets,
    IWidgetEnablementStore enablement) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Ayarlar";
        ViewData["Nav"] = "settings";
        return View();
    }

    [HttpGet("themes")]
    public IActionResult Themes()
    {
        ViewData["Title"] = "Temalar";
        ViewData["Nav"] = "settings-themes";

        var activeId = themes.ActiveThemeId;
        var model = new SettingsThemesViewModel
        {
            ActiveThemeId = activeId,
            Themes = themes.Themes
                .OrderBy(t => t.Manifest.Id, StringComparer.OrdinalIgnoreCase)
                .Select(t => new SettingsThemeRow
                {
                    Id = t.Manifest.Id,
                    Name = t.Manifest.Name,
                    Version = t.Manifest.Version,
                    Description = t.Manifest.Description,
                    ZoneCount = t.Manifest.Zones.Count,
                    IsActive = string.Equals(t.Manifest.Id, activeId, StringComparison.OrdinalIgnoreCase)
                })
                .ToList()
        };
        return View(model);
    }

    [HttpPost("themes/activate")]
    [ValidateAntiForgeryToken]
    public IActionResult ActivateTheme(string themeId)
    {
        if (string.IsNullOrWhiteSpace(themeId))
        {
            TempData["Error"] = "Tema kimliği gerekli.";
            return RedirectToAction(nameof(Themes));
        }

        try
        {
            themes.SetActive(themeId.Trim());
            TempData["Message"] = $"Aktif tema: {themeId.Trim()}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Themes));
    }

    [HttpGet("widgets")]
    public IActionResult Widgets()
    {
        ViewData["Title"] = "Widget’lar";
        ViewData["Nav"] = "settings-widgets";

        var model = new SettingsWidgetsViewModel
        {
            Widgets = widgets.Strategies
                .OrderBy(s => s.WidgetType, StringComparer.OrdinalIgnoreCase)
                .Select(s => new SettingsWidgetRow
                {
                    Type = s.WidgetType,
                    Label = s.Manifest.Label,
                    Version = s.Manifest.Version,
                    Description = s.Manifest.Description,
                    FieldCount = s.Manifest.Fields.Count,
                    IsEnabled = enablement.IsEnabled(s.WidgetType)
                })
                .ToList()
        };
        return View(model);
    }

    [HttpPost("widgets/enablement")]
    [ValidateAntiForgeryToken]
    public IActionResult SetWidgetEnablement(string widgetType, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
        {
            TempData["Error"] = "Widget tipi gerekli.";
            return RedirectToAction(nameof(Widgets));
        }

        var type = widgetType.Trim();
        if (widgets.GetStrategy(type) is null)
        {
            TempData["Error"] = $"Widget kayıtlı değil: {type}";
            return RedirectToAction(nameof(Widgets));
        }

        enablement.SetEnabled(type, enabled);
        TempData["Message"] = enabled
            ? $"Widget etkin: {type}"
            : $"Widget devre dışı: {type}";
        return RedirectToAction(nameof(Widgets));
    }
}

/// <summary>Ayarlar → temalar view modeli.</summary>
public sealed class SettingsThemesViewModel
{
    public required string ActiveThemeId { get; init; }
    public required IReadOnlyList<SettingsThemeRow> Themes { get; init; }
}

/// <summary>Tema satırı.</summary>
public sealed class SettingsThemeRow
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Version { get; init; }
    public string? Description { get; init; }
    public required int ZoneCount { get; init; }
    public required bool IsActive { get; init; }
}

/// <summary>Ayarlar → widget’lar view modeli.</summary>
public sealed class SettingsWidgetsViewModel
{
    public required IReadOnlyList<SettingsWidgetRow> Widgets { get; init; }
}

/// <summary>Widget satırı.</summary>
public sealed class SettingsWidgetRow
{
    public required string Type { get; init; }
    public required string Label { get; init; }
    public required string Version { get; init; }
    public string? Description { get; init; }
    public required int FieldCount { get; init; }
    public required bool IsEnabled { get; init; }
}
