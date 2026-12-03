using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Core.Seo;

/// <summary>
/// Public sayfa SEO meta — içerik + tema alanlarından title/description/image + canonical +
/// JSON-LD / breadcrumb.
/// </summary>
public interface IZestPublicSeoComposer
{
    ZestSeoMeta ForLivePage(
        DynamicPageDocument page,
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string? siteName = null);

    ZestSeoMeta ForCatalogList(
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string title,
        string? description = null,
        string? imageUrl = null,
        string? siteName = null,
        string? categoryTitle = null,
        string? categoryPath = null);

    ZestSeoMeta ForCatalogProduct(
        CatalogEntryDocument product,
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string? siteName = null,
        string? categoryTitle = null,
        string? categoryPath = null);

    ZestSeoMeta ForSimple(
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string title,
        string? description = null,
        string? imageUrl = null,
        string? siteName = null,
        string ogType = "website");

    string BuildRobotsTxt(string publicBaseUrl);
}
