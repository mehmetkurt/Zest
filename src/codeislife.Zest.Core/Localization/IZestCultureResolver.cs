namespace codeislife.Zest.Core.Localization;

/// <summary>
/// İstekten kültür çözümleme — query / Accept-Language / site varsayılanı.
/// </summary>
public interface IZestCultureResolver
{
    ZestCultureInfo Resolve(ZestCultureResolveRequest request);
}

/// <param name="ExplicitCulture">Query veya route ile verilen kültür (ör. <c>?culture=en-US</c>).</param>
/// <param name="AcceptLanguage">HTTP Accept-Language ham değeri.</param>
/// <param name="SiteDefaultCultureName">Aktif sitenin varsayılan kültürü.</param>
public sealed record ZestCultureResolveRequest(
    string? ExplicitCulture,
    string? AcceptLanguage,
    string? SiteDefaultCultureName);
