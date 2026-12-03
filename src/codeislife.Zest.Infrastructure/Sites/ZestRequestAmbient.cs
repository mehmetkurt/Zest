using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// Scoped ambient — middleware tarafından doldurulur; site + culture context.
/// </summary>
public sealed class ZestRequestAmbient : IZestSiteContext, IZestCultureContext
{
    private ZestSite? _site;
    private ZestCultureInfo? _culture;
    private string? _uiCultureName;
    private string? _contentCultureName;

    public ZestSite Current =>
        _site ?? throw new InvalidOperationException(
            "Site context henüz çözülmedi. UseZestSiteAndCulture() middleware'ini ekleyin.");

    ZestCultureInfo IZestCultureContext.Current =>
        _culture ?? throw new InvalidOperationException(
            "Culture context henüz çözülmedi. UseZestSiteAndCulture() middleware'ini ekleyin.");

    public string UiCultureName =>
        _uiCultureName ?? throw new InvalidOperationException(
            "Culture context henüz çözülmedi. UseZestSiteAndCulture() middleware'ini ekleyin.");

    public string ContentCultureName =>
        _contentCultureName ?? throw new InvalidOperationException(
            "Culture context henüz çözülmedi. UseZestSiteAndCulture() middleware'ini ekleyin.");

    public bool IsResolved => _site is not null && _culture is not null;

    public void Set(ZestSite site, ZestCultureInfo culture, string? uiCultureName = null, string? contentCultureName = null)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(culture);

        _site = site;
        _culture = culture;
        _uiCultureName = string.IsNullOrWhiteSpace(uiCultureName) ? culture.Name : ZestCultureInfo.Normalize(uiCultureName);
        _contentCultureName = string.IsNullOrWhiteSpace(contentCultureName)
            ? culture.Name
            : ZestCultureInfo.Normalize(contentCultureName);
    }
}
