using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Gömülü <see cref="ZestSettingsDocument"/> + <see cref="IZestSiteSettingsStore"/> chrome overlay.
/// </summary>
public sealed class OverlayZestSettings(IZestSettings baseline, IZestSiteSettingsStore store) : IZestSettings
{
    public string Version => baseline.Version;

    public JsonElement? GetWidgetDefaults(string widgetType)
        => baseline.GetWidgetDefaults(widgetType);

    public string? GetWidgetString(string widgetType, string propertyName)
        => baseline.GetWidgetString(widgetType, propertyName);

    public IReadOnlyList<JsonElement> GetWidgetArray(string widgetType, string propertyName)
        => baseline.GetWidgetArray(widgetType, propertyName);

    public string? GetChromeString(string propertyName)
    {
        if (string.Equals(propertyName, "brand", StringComparison.OrdinalIgnoreCase))
        {
            var brand = store.GetOverlay()?.Brand;
            if (!string.IsNullOrWhiteSpace(brand))
                return brand.Trim();
        }

        return baseline.GetChromeString(propertyName);
    }

    public IReadOnlyList<ZestChromeNavItem> GetHeaderNav(bool includeDisabled = false)
    {
        var overlayNav = store.GetOverlay()?.HeaderNav;
        if (overlayNav is not null)
        {
            return includeDisabled
                ? overlayNav
                : overlayNav.Where(n => n.Enabled).ToList();
        }

        return baseline.GetHeaderNav(includeDisabled);
    }

    public IReadOnlyList<ZestChromeNavItem> GetFooterNav(bool includeDisabled = false)
    {
        var overlayNav = store.GetOverlay()?.FooterNav;
        if (overlayNav is not null)
        {
            return includeDisabled
                ? overlayNav
                : overlayNav.Where(n => n.Enabled).ToList();
        }

        return baseline.GetFooterNav(includeDisabled);
    }

    public ZestDisclosureBandSettings GetDisclosureBand()
        => store.GetOverlay()?.DisclosureBand ?? baseline.GetDisclosureBand();

    public ZestOrganizationSettings GetOrganization()
        => store.GetOverlay()?.Organization ?? baseline.GetOrganization();

    public ZestFloatingContactSettings GetFloatingContact()
        => store.GetOverlay()?.FloatingContact ?? baseline.GetFloatingContact();
}
