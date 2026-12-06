using System.Net;
using System.Text;
using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Seo;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Basit HTML layout renderer — zone’ları semantic section olarak basar + SEO head meta +
/// JSON-LD SSR + breadcrumb chrome + opsiyonel KVKK disclosure band + catalog public assets.
/// </summary>
public sealed class DefaultThemePageRenderer(
    IZestSettings? injectedSettings = null,
    IZestPublicAssetInjector? publicAssets = null,
    IZestAssetUrlBuilder? assetUrls = null,
    IZestThemeRegistry? themeRegistry = null) : IThemePageRenderer
{
    private static readonly Lazy<IZestSettings> EmbeddedSettings =
        new(() => ZestSettingsLoader.LoadEmbedded());

    private readonly IZestAssetUrlBuilder _assetUrls = assetUrls ?? new ZestAssetUrlBuilder();
    private readonly IZestThemeRegistry? _themeRegistry = themeRegistry;

    public string Render(
        IZestTheme theme,
        IReadOnlyDictionary<string, string> zoneHtml,
        string? documentTitle = null,
        ZestSeoMeta? seo = null,
        IZestSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(zoneHtml);
        settings ??= injectedSettings ?? EmbeddedSettings.Value;

        var manifest = theme.Manifest;
        // ActiveZestTheme Core wrapper — SWA assembly gerçek paket tipinden alınır.
        var packageTheme = theme is ActiveZestTheme && _themeRegistry is not null
            ? _themeRegistry.GetActiveTheme()
            : theme;
        var assemblyName = packageTheme.GetType().Assembly.GetName().Name ?? manifest.Id;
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

        var cssAssets = manifest.Assets.Where(a => a.Kind == ZestAssetKind.Css).ToList();
        if (cssAssets.Any(a => a.Path.Contains("fonts.googleapis.com", StringComparison.OrdinalIgnoreCase)))
        {
            sb.Append("  <link rel=\"preconnect\" href=\"https://fonts.googleapis.com\" />\n");
            sb.Append("  <link rel=\"preconnect\" href=\"https://fonts.gstatic.com\" crossorigin />\n");
        }

        foreach (var asset in cssAssets)
        {
            var href = _assetUrls.BuildUrl(assemblyName, asset.Path, manifest.Version);
            sb.Append("  <link rel=\"stylesheet\" href=\"")
                .Append(Encode(href))
                .Append("\" />\n");
        }

        if (publicAssets is not null)
            sb.Append(publicAssets.RenderCssHtml());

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

        // Tema FloatingContact zone yoksa chrome’u page-level ekle (Default/Harbor); zone varsa orada basılır.
        var hasFloatingZone = manifest.Zones.Any(z =>
            string.Equals(z.Id, "FloatingContact", StringComparison.OrdinalIgnoreCase));
        if (!hasFloatingZone)
        {
            var floatingHtml = DefaultThemeZoneContent.RenderFloatingContact(settings);
            if (!string.IsNullOrWhiteSpace(floatingHtml))
            {
                sb.Append("  <aside class=\"zest-zone zest-zone--pane\" data-zone-id=\"FloatingContact\" data-zone-role=\"pane\" data-chrome-floating=\"true\" aria-label=\"Floating Contact\">\n");
                sb.Append(floatingHtml);
                if (!floatingHtml.EndsWith('\n'))
                    sb.Append('\n');
                sb.Append("  </aside>\n");
            }
        }

        AppendDisclosureBand(sb, settings.GetDisclosureBand());

        foreach (var asset in manifest.Assets.Where(a => a.Kind == ZestAssetKind.Js))
        {
            var href = _assetUrls.BuildUrl(assemblyName, asset.Path, manifest.Version);
            sb.Append("  <script src=\"")
                .Append(Encode(href))
                .Append("\" defer></script>\n");
        }

        if (publicAssets is not null)
            sb.Append(publicAssets.RenderJsHtml());

        sb.Append("</body>\n</html>\n");
        return sb.ToString();
    }

    private static void AppendDisclosureBand(StringBuilder sb, ZestDisclosureBandSettings band)
    {
        if (!band.Enabled || string.IsNullOrWhiteSpace(band.Text))
            return;

        sb.Append("  <aside class=\"zest-disclosure-band\" data-disclosure-band=\"true\" role=\"note\" aria-label=\"Aydınlatma\" hidden>\n");
        sb.Append("    <p class=\"zest-disclosure-band__text\">");
        sb.Append(Encode(band.Text));
        if (!string.IsNullOrWhiteSpace(band.LinkHref) && !string.IsNullOrWhiteSpace(band.LinkLabel))
        {
            sb.Append(" <a href=\"")
                .Append(Encode(band.LinkHref))
                .Append("\">")
                .Append(Encode(band.LinkLabel))
                .Append("</a>");
        }

        sb.Append("</p>\n");
        sb.Append("    <button type=\"button\" class=\"zest-disclosure-band__dismiss\" data-disclosure-dismiss=\"true\">Tamam</button>\n");
        sb.Append("  </aside>\n");
        sb.Append("  <script>\n");
        sb.Append("  (function () {\n");
        sb.Append("    var key = \"zest.disclosure.dismissed\";\n");
        sb.Append("    var band = document.querySelector(\"[data-disclosure-band]\");\n");
        sb.Append("    if (!band) return;\n");
        sb.Append("    try { if (localStorage.getItem(key) === \"1\") return; } catch (e) {}\n");
        sb.Append("    band.hidden = false;\n");
        sb.Append("    var btn = band.querySelector(\"[data-disclosure-dismiss]\");\n");
        sb.Append("    if (btn) btn.addEventListener(\"click\", function () {\n");
        sb.Append("      band.hidden = true;\n");
        sb.Append("      try { localStorage.setItem(key, \"1\"); } catch (e) {}\n");
        sb.Append("    });\n");
        sb.Append("  })();\n");
        sb.Append("  </script>\n");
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
