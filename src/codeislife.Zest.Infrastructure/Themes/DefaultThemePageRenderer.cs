using System.Net;
using System.Text;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Seo;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Basit HTML layout renderer — zone’ları semantic section olarak basar + SEO head meta +
/// JSON-LD SSR + breadcrumb chrome.
/// </summary>
public sealed class DefaultThemePageRenderer : IThemePageRenderer
{
    public string Render(
        IZestTheme theme,
        IReadOnlyDictionary<string, string> zoneHtml,
        string? documentTitle = null,
        ZestSeoMeta? seo = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(zoneHtml);

        var manifest = theme.Manifest;
        var title = !string.IsNullOrWhiteSpace(seo?.Title)
            ? seo!.Title.Trim()
            : string.IsNullOrWhiteSpace(documentTitle) ? manifest.Name : documentTitle.Trim();
        var ogSiteName = !string.IsNullOrWhiteSpace(seo?.SiteName)
            ? seo!.SiteName!.Trim()
            : manifest.Name;

        var sb = new StringBuilder(4096);
        sb.Append("<!DOCTYPE html>\n");
        sb.Append("<html lang=\"tr\">\n<head>\n");
        sb.Append("  <meta charset=\"utf-8\" />\n");
        sb.Append("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\n");
        sb.Append("  <title>")
            .Append(Encode(title))
            .Append(" — Zest</title>\n");
        sb.Append("  <meta name=\"generator\" content=\"Zest CMS / code is life\" />\n");

        AppendSeoMeta(sb, seo, title, ogSiteName);
        AppendJsonLd(sb, seo);

        var cssAssets = manifest.Assets.Where(a => a.Kind == ZestThemeAssetKind.Css).ToList();
        if (cssAssets.Any(a => a.Path.Contains("fonts.googleapis.com", StringComparison.OrdinalIgnoreCase)))
        {
            sb.Append("  <link rel=\"preconnect\" href=\"https://fonts.googleapis.com\" />\n");
            sb.Append("  <link rel=\"preconnect\" href=\"https://fonts.gstatic.com\" crossorigin />\n");
        }

        foreach (var asset in cssAssets)
        {
            sb.Append("  <link rel=\"stylesheet\" href=\"")
                .Append(Encode(asset.Path))
                .Append("\" />\n");
        }

        sb.Append("</head>\n<body class=\"zest-theme\" data-theme-id=\"")
            .Append(Encode(manifest.Id))
            .Append("\">\n");
        sb.Append("  <a class=\"zest-skip-link\" href=\"#zest-content\">İçeriğe atla</a>\n");

        if (seo?.Breadcrumbs is { Count: > 0 })
        {
            var crumbHtml = ZestJsonLdBuilder.RenderBreadcrumbHtml(seo.Breadcrumbs);
            foreach (var line in crumbHtml.Split('\n'))
            {
                if (string.IsNullOrEmpty(line))
                    continue;
                sb.Append("  ").Append(line).Append('\n');
            }
        }

        foreach (var zone in manifest.Zones)
        {
            zoneHtml.TryGetValue(zone.Id, out var html);
            html ??= string.Empty;
            var role = zone.Role.ToString().ToLowerInvariant();
            sb.Append("  <section class=\"zest-zone zest-zone--")
                .Append(Encode(role))
                .Append("\" data-zone-id=\"")
                .Append(Encode(zone.Id))
                .Append("\" data-zone-role=\"")
                .Append(Encode(role))
                .Append("\" aria-label=\"")
                .Append(Encode(zone.DisplayName ?? zone.Id))
                .Append("\">\n");
            sb.Append(html);
            if (!html.EndsWith('\n'))
                sb.Append('\n');
            sb.Append("  </section>\n");
        }

        foreach (var asset in manifest.Assets.Where(a => a.Kind == ZestThemeAssetKind.Js))
        {
            sb.Append("  <script src=\"")
                .Append(Encode(asset.Path))
                .Append("\" defer></script>\n");
        }

        sb.Append("</body>\n</html>\n");
        return sb.ToString();
    }

    private static void AppendSeoMeta(StringBuilder sb, ZestSeoMeta? seo, string title, string siteName)
    {
        if (seo is null)
            return;

        if (!string.IsNullOrWhiteSpace(seo.Description))
        {
            sb.Append("  <meta name=\"description\" content=\"")
                .Append(Encode(seo.Description))
                .Append("\" />\n");
        }

        if (!string.IsNullOrWhiteSpace(seo.CanonicalUrl))
        {
            sb.Append("  <link rel=\"canonical\" href=\"")
                .Append(Encode(seo.CanonicalUrl))
                .Append("\" />\n");
        }

        var ogTitle = string.IsNullOrWhiteSpace(seo.Title) ? title : seo.Title.Trim();
        var ogType = string.IsNullOrWhiteSpace(seo.OgType) ? "website" : seo.OgType.Trim();

        sb.Append("  <meta property=\"og:type\" content=\"")
            .Append(Encode(ogType))
            .Append("\" />\n");
        sb.Append("  <meta property=\"og:title\" content=\"")
            .Append(Encode(ogTitle))
            .Append("\" />\n");
        sb.Append("  <meta property=\"og:site_name\" content=\"")
            .Append(Encode(siteName))
            .Append("\" />\n");

        if (!string.IsNullOrWhiteSpace(seo.Description))
        {
            sb.Append("  <meta property=\"og:description\" content=\"")
                .Append(Encode(seo.Description))
                .Append("\" />\n");
        }

        if (!string.IsNullOrWhiteSpace(seo.CanonicalUrl))
        {
            sb.Append("  <meta property=\"og:url\" content=\"")
                .Append(Encode(seo.CanonicalUrl))
                .Append("\" />\n");
        }

        if (!string.IsNullOrWhiteSpace(seo.ImageUrl))
        {
            sb.Append("  <meta property=\"og:image\" content=\"")
                .Append(Encode(seo.ImageUrl))
                .Append("\" />\n");
        }

        var twitterCard = string.IsNullOrWhiteSpace(seo.ImageUrl) ? "summary" : "summary_large_image";
        sb.Append("  <meta name=\"twitter:card\" content=\"")
            .Append(twitterCard)
            .Append("\" />\n");
        sb.Append("  <meta name=\"twitter:title\" content=\"")
            .Append(Encode(ogTitle))
            .Append("\" />\n");

        if (!string.IsNullOrWhiteSpace(seo.Description))
        {
            sb.Append("  <meta name=\"twitter:description\" content=\"")
                .Append(Encode(seo.Description))
                .Append("\" />\n");
        }

        if (!string.IsNullOrWhiteSpace(seo.ImageUrl))
        {
            sb.Append("  <meta name=\"twitter:image\" content=\"")
                .Append(Encode(seo.ImageUrl))
                .Append("\" />\n");
        }
    }

    private static void AppendJsonLd(StringBuilder sb, ZestSeoMeta? seo)
    {
        if (seo?.JsonLdDocuments is not { Count: > 0 })
            return;

        foreach (var doc in seo.JsonLdDocuments)
        {
            if (string.IsNullOrWhiteSpace(doc))
                continue;
            sb.Append("  <script type=\"application/ld+json\">");
            sb.Append(doc.Trim());
            sb.Append("</script>\n");
        }
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
