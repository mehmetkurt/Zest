using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Global <c>zest.settings.json</c> — widget varsayılanları + Public chrome (Header/Footer IA nav, KVKK band).
/// Temada iş mantığı yok; yalnız veri. Override: gömülü Core → (ileride host dosyası).
/// </summary>
public interface IZestSettings
{
    /// <summary>Ayar belgesi sürümü.</summary>
    string Version { get; }

    /// <summary>Widget tipi için defaults nesnesi; yoksa <c>null</c>.</summary>
    JsonElement? GetWidgetDefaults(string widgetType);

    /// <summary>Widget defaults içinden string alan.</summary>
    string? GetWidgetString(string widgetType, string propertyName);

    /// <summary>Widget defaults içinden dizi alan (tiles / counters / items / fields).</summary>
    IReadOnlyList<JsonElement> GetWidgetArray(string widgetType, string propertyName);

    /// <summary>Chrome string alan (<c>brand</c> vb.).</summary>
    string? GetChromeString(string propertyName);

    /// <summary>Header IA nav — yalnızca <c>enabled</c> öğeler (veya tümü <paramref name="includeDisabled"/>).</summary>
    IReadOnlyList<ZestChromeNavItem> GetHeaderNav(bool includeDisabled = false);

    /// <summary>Footer legal/nav — yalnızca <c>enabled</c> öğeler (veya tümü <paramref name="includeDisabled"/>).</summary>
    IReadOnlyList<ZestChromeNavItem> GetFooterNav(bool includeDisabled = false);

    /// <summary>KVKK / çerez-aydınlatma bandı ayarları.</summary>
    ZestDisclosureBandSettings GetDisclosureBand();

    /// <summary>Organization / LocalBusiness — JSON-LD ve site kimliği kaynağı.</summary>
    ZestOrganizationSettings GetOrganization();

    /// <summary>Sticky / floating iletişim chrome (tel / WA / mailto).</summary>
    ZestFloatingContactSettings GetFloatingContact();
}
