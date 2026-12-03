using System.Net;
using System.Text;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>
/// Public makale HTML — liste/detay (<c>/yazi</c>); full CPT yok.
/// </summary>
public sealed class ArticlePublicHtmlRenderer(
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IZestSettings? settings = null)
{
    public async Task<string> RenderListAsync(
        IReadOnlyList<CatalogEntryDocument> articles,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(articles);
        ArgumentNullException.ThrowIfNull(theme);

        var ordered = articles
            .OrderBy(ParseSort)
            .ThenByDescending(a => a.UpdatedAtUtc)
            .ThenBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog zest-article" id="zest-content" data-article="list">
              <header class="zest-catalog-header">
                <p class="zest-catalog-eyebrow">Yazılar</p>
                <h1>Yazılar</h1>
                <p class="zest-catalog-lead">Makaleler ve içerik notları.</p>
              </header>
            """);

        if (ordered.Count == 0)
        {
            sb.Append("  <p class=\"zest-catalog-empty\">Henüz yazı yok.</p>\n");
        }
        else
        {
            sb.Append("  <ul class=\"zest-catalog-grid\">\n");
            foreach (var article in ordered)
            {
                sb.Append("    <li class=\"zest-catalog-card\">\n");
                sb.Append("      <a class=\"zest-catalog-card-link\" href=\"/yazi/");
                sb.Append(Encode(article.Slug));
                sb.Append("\">\n");
                AppendImage(sb, article, compact: true);
                sb.Append("        <h2 class=\"zest-catalog-card-title\">");
                sb.Append(Encode(article.Title));
                sb.Append("</h2>\n");
                var summary = Get(article, ZestCatalogFieldKeys.Summary);
                if (!string.IsNullOrWhiteSpace(summary))
                {
                    sb.Append("        <p class=\"zest-catalog-card-summary\">");
                    sb.Append(Encode(summary));
                    sb.Append("</p>\n");
                }

                sb.Append("      </a>\n    </li>\n");
            }

            sb.Append("  </ul>\n");
        }

        sb.Append("</main>\n");
        return await WrapThemeAsync(theme, sb.ToString(), "Yazılar", seo, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<string> RenderDetailAsync(
        CatalogEntryDocument article,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(article);
        ArgumentNullException.ThrowIfNull(theme);

        var seoTitle = Get(article, ZestCatalogFieldKeys.SeoTitle);
        var documentTitle = string.IsNullOrWhiteSpace(seoTitle) ? article.Title : seoTitle!;
        var seoDescription = Get(article, ZestCatalogFieldKeys.SeoDescription);
        var summary = Get(article, ZestCatalogFieldKeys.Summary);
        var body = Get(article, ZestCatalogFieldKeys.Body);

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog zest-article zest-catalog-detail" id="zest-content" data-article="detail" data-article-slug="
            """);
        sb.Append(Encode(article.Slug));
        sb.Append("""
            ">
              <header class="zest-catalog-detail-header">
                <p class="zest-catalog-eyebrow"><a href="/yazi">← Yazılar</a></p>
                <h1>
            """);
        sb.Append(Encode(article.Title));
        sb.Append("</h1>\n");
        if (!string.IsNullOrWhiteSpace(seoDescription) || !string.IsNullOrWhiteSpace(summary))
        {
            sb.Append("    <p class=\"zest-catalog-lead\">");
            sb.Append(Encode(string.IsNullOrWhiteSpace(seoDescription) ? summary! : seoDescription!));
            sb.Append("</p>\n");
        }

        sb.Append("  </header>\n");
        AppendImage(sb, article, compact: false);

        if (!string.IsNullOrWhiteSpace(body))
        {
            sb.Append("  <section class=\"zest-catalog-body\" data-article-hook=\"body\">\n    <p>");
            sb.Append(Encode(body));
            sb.Append("</p>\n  </section>\n");
        }

        sb.Append("</main>\n");
        return await WrapThemeAsync(theme, sb.ToString(), documentTitle, seo, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<string> WrapThemeAsync(
        IZestTheme theme,
        string contentHtml,
        string documentTitle,
        ZestSeoMeta? seo,
        CancellationToken cancellationToken)
    {
        var assigned = await paneAssignments
            .RenderAssignedZonesAsync(theme, cancellationToken)
            .ConfigureAwait(false);
        var zones = DefaultThemeZoneContent.Build(
            theme,
            features: null,
            contentHtml: contentHtml,
            assignedZoneHtml: assigned,
            settings: settings);
        return themePageRenderer.Render(theme, zones, documentTitle: documentTitle, seo: seo, settings: settings);
    }

    private static void AppendImage(StringBuilder sb, CatalogEntryDocument article, bool compact)
    {
        var image = Get(article, ZestCatalogFieldKeys.Image);
        if (string.IsNullOrWhiteSpace(image))
            return;

        var css = compact ? "zest-catalog-card-media" : "zest-catalog-detail-media";
        var indent = compact ? "        " : "  ";
        var loading = compact ? "lazy" : "eager";
        var fetchPriority = compact ? string.Empty : " fetchpriority=\"high\"";
        sb.Append(indent);
        sb.Append("<img class=\"");
        sb.Append(css);
        sb.Append("\" src=\"");
        sb.Append(Encode(image));
        sb.Append("\" alt=\"");
        sb.Append(Encode(article.Title));
        sb.Append("\" width=\"800\" height=\"600\" loading=\"");
        sb.Append(loading);
        sb.Append("\" decoding=\"async\"");
        sb.Append(fetchPriority);
        sb.Append(" />\n");
    }

    private static int ParseSort(CatalogEntryDocument entry)
    {
        var raw = Get(entry, ZestCatalogFieldKeys.SortOrder);
        return int.TryParse(raw, out var n) ? n : int.MaxValue;
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
