using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;
using Microsoft.AspNetCore.Http;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// Host / query / Accept-Language ile site + kültür ambient'ini doldurur.
/// </summary>
public sealed class ZestSiteAndCultureMiddleware
{
    public const string CultureQueryKey = "culture";
    public const string ContentCultureQueryKey = "content-culture";
    public const string SiteQueryKey = "site";
    public const string SiteHeaderName = "X-Zest-Site";

    private readonly RequestDelegate _next;

    public ZestSiteAndCultureMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(
        HttpContext httpContext,
        ZestRequestAmbient ambient,
        IZestSiteResolver siteResolver,
        IZestCultureResolver cultureResolver,
        IZestCultureCatalog cultureCatalog)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var query = httpContext.Request.Query;
        var explicitSite = FirstNonEmpty(
            query[SiteQueryKey].FirstOrDefault(),
            httpContext.Request.Headers[SiteHeaderName].FirstOrDefault());

        var site = siteResolver.Resolve(new ZestSiteResolveRequest(
            HostName: httpContext.Request.Host.Host,
            ExplicitSiteId: explicitSite));

        var explicitCulture = query[CultureQueryKey].FirstOrDefault();
        var culture = cultureResolver.Resolve(new ZestCultureResolveRequest(
            ExplicitCulture: explicitCulture,
            AcceptLanguage: httpContext.Request.Headers.AcceptLanguage.FirstOrDefault(),
            SiteDefaultCultureName: site.DefaultCultureName));

        // content-culture query: yalnızca IsContentCulture katalog girdileri; UI kültüründen bağımsız kalabilir
        var contentCulture = ResolveContentCultureName(
            cultureCatalog,
            query[ContentCultureQueryKey].FirstOrDefault(),
            fallback: culture.Name);

        ambient.Set(site, culture, uiCultureName: culture.Name, contentCultureName: contentCulture);

        // Thread UI culture — ASP.NET / .NET format helpers
        var cultureInfo = CreateCulture(culture.Name);
        System.Globalization.CultureInfo.CurrentCulture = cultureInfo;
        System.Globalization.CultureInfo.CurrentUICulture = cultureInfo;

        await _next(httpContext).ConfigureAwait(false);
    }

    private static System.Globalization.CultureInfo CreateCulture(string name)
    {
        try
        {
            return System.Globalization.CultureInfo.GetCultureInfo(name);
        }
        catch (System.Globalization.CultureNotFoundException)
        {
            return System.Globalization.CultureInfo.InvariantCulture;
        }
    }

    private static string ResolveContentCultureName(
        IZestCultureCatalog catalog,
        string? explicitContentCulture,
        string fallback)
    {
        if (!string.IsNullOrWhiteSpace(explicitContentCulture))
        {
            var found = catalog.Find(explicitContentCulture);
            if (found is not null && found.IsContentCulture)
                return found.Name;
        }

        var fallbackInfo = catalog.Find(fallback);
        if (fallbackInfo is not null && fallbackInfo.IsContentCulture)
            return fallbackInfo.Name;

        return catalog.Cultures.FirstOrDefault(c => c.IsContentCulture)?.Name
               ?? catalog.DefaultCulture.Name;
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return null;
    }
}
