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

    /// <summary>Proje listesi — breadcrumb: Ana Sayfa → Projeler.</summary>
    ZestSeoMeta ForProjectList(
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null);

    /// <summary>Proje detay — breadcrumb: Ana Sayfa → Projeler → başlık.</summary>
    ZestSeoMeta ForProjectDetail(
        CatalogEntryDocument project,
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null);

    /// <summary>Makale listesi — breadcrumb: Ana Sayfa → Yazılar.</summary>
    ZestSeoMeta ForArticleList(
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null);

    /// <summary>Makale detay — breadcrumb: Ana Sayfa → Yazılar → başlık; JSON-LD Article.</summary>
    ZestSeoMeta ForArticleDetail(
        CatalogEntryDocument article,
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null);

    string BuildRobotsTxt(string publicBaseUrl);
}
