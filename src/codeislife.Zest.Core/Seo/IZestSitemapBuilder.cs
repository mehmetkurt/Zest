namespace codeislife.Zest.Core.Seo;

/// <summary>
/// Public sitemap.xml — statik rotalar + yayınlanmış sayfalar + katalog ürün URL’leri.
/// Marketplace / Admin yüzeyleri yok.
/// </summary>
public interface IZestSitemapBuilder
{
    Task<IReadOnlyList<ZestSitemapEntry>> BuildEntriesAsync(
        string publicBaseUrl,
        CancellationToken cancellationToken = default);

    Task<string> BuildXmlAsync(
        string publicBaseUrl,
        CancellationToken cancellationToken = default);
}
