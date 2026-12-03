using System.Globalization;
using System.Net;
using System.Text;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;

namespace codeislife.Zest.Infrastructure.Seo;

/// <summary>
/// sitemap.xml — statik Public rotalar + live sayfalar + katalog ürün/kategori URL’leri.
/// </summary>
public sealed class ZestSitemapBuilder(
    IPagePublisher pages,
    ICatalogStore catalog) : IZestSitemapBuilder
{
    /// <summary>Contents seed home slug ile aynı; Modules bağlanmaz.</summary>
    private const string HomeSlug = "home";

    private static readonly string[] StaticPaths =
    [
        "/",
        "/urunler",
        "/projeler",
        "/yazi",
        "/teklif",
        "/partner",
        "/kvkk"
    ];

    public async Task<IReadOnlyList<ZestSitemapEntry>> BuildEntriesAsync(
        string publicBaseUrl,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicBaseUrl);

        var entries = new List<ZestSitemapEntry>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Add(string path, DateTimeOffset? lastMod = null, string? changeFreq = null, decimal? priority = null)
        {
            var loc = ZestPublicUrl.Combine(publicBaseUrl, path);
            if (!seen.Add(loc))
                return;

            entries.Add(new ZestSitemapEntry
            {
                Loc = loc,
                LastModUtc = lastMod,
                ChangeFreq = changeFreq,
                Priority = priority
            });
        }

        foreach (var path in StaticPaths)
        {
            var priority = path == "/" ? 1.0m : 0.8m;
            Add(path, changeFreq: "weekly", priority: priority);
        }

        var livePages = await pages.ListLiveAsync(cancellationToken).ConfigureAwait(false);
        foreach (var page in livePages.OrderBy(p => p.Slug, StringComparer.OrdinalIgnoreCase))
        {
            if (IsReservedSlug(page.Slug))
                continue;

            var path = string.Equals(page.Slug, HomeSlug, StringComparison.OrdinalIgnoreCase)
                ? "/"
                : "/" + page.Slug;
            Add(path, page.PublishedAtUtc ?? page.UpdatedAtUtc, "weekly", path == "/" ? 1.0m : 0.7m);
        }

        var categories = await catalog
            .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        foreach (var category in categories.OrderBy(c => c.Slug, StringComparer.OrdinalIgnoreCase))
        {
            Add(
                "/urunler?kategori=" + Uri.EscapeDataString(category.Slug),
                category.UpdatedAtUtc,
                "weekly",
                0.6m);
        }

        var products = await catalog
            .ListAsync(ZestCatalogAliases.Product, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        foreach (var product in products.OrderBy(p => p.Slug, StringComparer.OrdinalIgnoreCase))
        {
            Add("/urunler/" + product.Slug, product.UpdatedAtUtc, "weekly", 0.7m);
        }

        var projects = await catalog
            .ListAsync(ZestCatalogAliases.Project, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        foreach (var project in projects.OrderBy(p => p.Slug, StringComparer.OrdinalIgnoreCase))
        {
            Add("/projeler/" + project.Slug, project.UpdatedAtUtc, "weekly", 0.65m);
        }

        var articles = await catalog
            .ListAsync(ZestCatalogAliases.Article, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        foreach (var article in articles.OrderBy(a => a.Slug, StringComparer.OrdinalIgnoreCase))
        {
            Add("/yazi/" + article.Slug, article.UpdatedAtUtc, "weekly", 0.65m);
        }

        return entries;
    }

    public async Task<string> BuildXmlAsync(
        string publicBaseUrl,
        CancellationToken cancellationToken = default)
    {
        var entries = await BuildEntriesAsync(publicBaseUrl, cancellationToken).ConfigureAwait(false);
        var sb = new StringBuilder(entries.Count * 160 + 128);
        sb.Append("""
            <?xml version="1.0" encoding="UTF-8"?>
            <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">

            """);

        foreach (var entry in entries)
        {
            sb.Append("  <url>\n    <loc>");
            sb.Append(EncodeXml(entry.Loc));
            sb.Append("</loc>\n");
            if (entry.LastModUtc is { } lastMod)
            {
                sb.Append("    <lastmod>");
                sb.Append(lastMod.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                sb.Append("</lastmod>\n");
            }

            if (!string.IsNullOrWhiteSpace(entry.ChangeFreq))
            {
                sb.Append("    <changefreq>");
                sb.Append(EncodeXml(entry.ChangeFreq));
                sb.Append("</changefreq>\n");
            }

            if (entry.Priority is { } priority)
            {
                sb.Append("    <priority>");
                sb.Append(priority.ToString("0.0", CultureInfo.InvariantCulture));
                sb.Append("</priority>\n");
            }

            sb.Append("  </url>\n");
        }

        sb.Append("</urlset>\n");
        return sb.ToString();
    }

    private static bool IsReservedSlug(string slug) =>
        string.Equals(slug, "urunler", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "projeler", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "yazi", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "teklif", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "kvkk", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "api", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "themes", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "hubs", StringComparison.OrdinalIgnoreCase)
        || slug.StartsWith('_');

    private static string EncodeXml(string value) => WebUtility.HtmlEncode(value);
}
