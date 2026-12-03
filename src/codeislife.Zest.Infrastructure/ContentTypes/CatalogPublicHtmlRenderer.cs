using System.Net;
using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>
/// Public katalog HTML — liste/detay Content zone; fiyat gizlenebilir; related/PDF/video kancaları.
/// Teklif CTA → <c>/teklif?urun=</c>; cart OUT.
/// </summary>
public sealed class CatalogPublicHtmlRenderer(
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<string> RenderListAsync(
        IReadOnlyList<CatalogEntryDocument> products,
        IReadOnlyList<CatalogEntryDocument> categories,
        IZestTheme theme,
        string? categorySlug = null,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(theme);

        var filtered = string.IsNullOrWhiteSpace(categorySlug)
            ? products
            : products
                .Where(p => string.Equals(
                    Get(p, ZestCatalogFieldKeys.CategorySlug),
                    categorySlug,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

        var activeCategory = string.IsNullOrWhiteSpace(categorySlug)
            ? null
            : categories.FirstOrDefault(c =>
                string.Equals(c.Slug, categorySlug, StringComparison.OrdinalIgnoreCase));

        var title = activeCategory?.Title ?? "Ürünler";
        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog" id="zest-content" data-catalog="product-list">
              <header class="zest-catalog-header">
                <p class="zest-catalog-eyebrow">Katalog</p>
                <h1>
            """);
        sb.Append(Encode(title));
        sb.Append("""
            </h1>
                <p class="zest-catalog-lead">Özel üretim teklif modeli — sepet yok.</p>
              </header>
            """);

        if (categories.Count > 0)
        {
            sb.Append("""
              <nav class="zest-catalog-categories" aria-label="Ürün kategorileri">
                <a class="zest-catalog-cat
            """);
            sb.Append(string.IsNullOrWhiteSpace(categorySlug) ? " is-active" : string.Empty);
            sb.Append("""
            " href="/urunler">Tümü</a>
            """);
            foreach (var cat in categories.OrderBy(c => ParseSort(c)).ThenBy(c => c.Title, StringComparer.OrdinalIgnoreCase))
            {
                var active = string.Equals(cat.Slug, categorySlug, StringComparison.OrdinalIgnoreCase);
                sb.Append("    <a class=\"zest-catalog-cat");
                if (active)
                    sb.Append(" is-active");
                sb.Append("\" href=\"/urunler?kategori=");
                sb.Append(Encode(cat.Slug));
                sb.Append("\">");
                sb.Append(Encode(cat.Title));
                sb.Append("</a>\n");
            }

            sb.Append("  </nav>\n");
        }

        if (filtered.Count == 0)
        {
            sb.Append("""
              <p class="zest-catalog-empty">Bu kategoride henüz ürün yok.</p>
            """);
        }
        else
        {
            sb.Append("  <ul class=\"zest-catalog-grid\">\n");
            foreach (var product in filtered)
            {
                sb.Append("    <li class=\"zest-catalog-card\">\n");
                sb.Append("      <a class=\"zest-catalog-card-link\" href=\"/urunler/");
                sb.Append(Encode(product.Slug));
                sb.Append("\">\n");
                AppendCatalogImage(sb, product, compact: true);
                sb.Append("        <h2 class=\"zest-catalog-card-title\">");
                sb.Append(Encode(product.Title));
                sb.Append("</h2>\n");
                var summary = Get(product, ZestCatalogFieldKeys.Summary);
                if (!string.IsNullOrWhiteSpace(summary))
                {
                    sb.Append("        <p class=\"zest-catalog-card-summary\">");
                    sb.Append(Encode(summary));
                    sb.Append("</p>\n");
                }

                AppendPriceOrQuote(sb, product, compact: true);
                sb.Append("      </a>\n    </li>\n");
            }

            sb.Append("  </ul>\n");
        }

        sb.Append("</main>\n");
        return await WrapThemeAsync(theme, sb.ToString(), documentTitle: title, seo, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<string> RenderDetailAsync(
        CatalogEntryDocument product,
        IReadOnlyList<CatalogEntryDocument> related,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(related);
        ArgumentNullException.ThrowIfNull(theme);

        var seoTitle = Get(product, ZestCatalogFieldKeys.SeoTitle);
        var documentTitle = string.IsNullOrWhiteSpace(seoTitle) ? product.Title : seoTitle!;
        var seoDescription = Get(product, ZestCatalogFieldKeys.SeoDescription);
        var summary = Get(product, ZestCatalogFieldKeys.Summary);
        var body = Get(product, ZestCatalogFieldKeys.Body);
        var sku = Get(product, ZestCatalogFieldKeys.Sku);
        var categorySlug = Get(product, ZestCatalogFieldKeys.CategorySlug);
        var pdfUrl = Get(product, ZestCatalogFieldKeys.PdfUrl);
        var videoUrl = Get(product, ZestCatalogFieldKeys.VideoUrl);
        var specs = ParseSpecs(Get(product, ZestCatalogFieldKeys.SpecsJson));

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog zest-catalog-detail" id="zest-content" data-catalog="product-detail" data-product-slug="
            """);
        sb.Append(Encode(product.Slug));
        sb.Append("""
            ">
              <nav class="zest-catalog-breadcrumb" aria-label="Breadcrumb">
                <a href="/urunler">Ürünler</a>
            """);
        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            sb.Append(" · <a href=\"/urunler?kategori=");
            sb.Append(Encode(categorySlug));
            sb.Append("\">");
            sb.Append(Encode(categorySlug));
            sb.Append("</a>");
        }

        sb.Append("""
              </nav>
              <header class="zest-catalog-detail-header">
                <h1>
            """);
        sb.Append(Encode(product.Title));
        sb.Append("</h1>\n");
        if (!string.IsNullOrWhiteSpace(sku))
        {
            sb.Append("    <p class=\"zest-catalog-sku\">SKU: ");
            sb.Append(Encode(sku));
            sb.Append("</p>\n");
        }

        if (!string.IsNullOrWhiteSpace(seoDescription) || !string.IsNullOrWhiteSpace(summary))
        {
            sb.Append("    <p class=\"zest-catalog-lead\">");
            sb.Append(Encode(string.IsNullOrWhiteSpace(seoDescription) ? summary! : seoDescription!));
            sb.Append("</p>\n");
        }

        AppendPriceOrQuote(sb, product, compact: false);
        sb.Append("  </header>\n");
        AppendCatalogImage(sb, product, compact: false);

        if (specs.Count > 0)
        {
            sb.Append("  <section class=\"zest-catalog-specs\" data-catalog-hook=\"specs\" aria-label=\"Teknik özellikler\">\n");
            sb.Append("    <h2>Teknik özellikler</h2>\n    <dl class=\"zest-catalog-specs__list\">\n");
            foreach (var spec in specs)
            {
                sb.Append("      <div class=\"zest-catalog-specs__row\"><dt>");
                sb.Append(Encode(spec.Label));
                sb.Append("</dt><dd>");
                sb.Append(Encode(spec.Value));
                sb.Append("</dd></div>\n");
            }

            sb.Append("    </dl>\n  </section>\n");
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            sb.Append("  <section class=\"zest-catalog-body\" data-catalog-hook=\"body\">\n    <p>");
            sb.Append(Encode(body));
            sb.Append("</p>\n  </section>\n");
        }

        AppendMediaHooks(sb, pdfUrl, videoUrl);

        if (related.Count > 0)
        {
            sb.Append("  <section class=\"zest-catalog-related\" data-catalog-hook=\"related\" aria-label=\"İlgili ürünler\">\n");
            sb.Append("    <h2>İlgili ürünler</h2>\n    <ul class=\"zest-catalog-grid zest-catalog-grid--related\">\n");
            foreach (var item in related)
            {
                sb.Append("      <li class=\"zest-catalog-card zest-catalog-card--related\">\n");
                sb.Append("        <a class=\"zest-catalog-card-link\" href=\"/urunler/");
                sb.Append(Encode(item.Slug));
                sb.Append("\">\n");
                AppendCatalogImage(sb, item, compact: true);
                sb.Append("          <h3 class=\"zest-catalog-card-title\">");
                sb.Append(Encode(item.Title));
                sb.Append("</h3>\n");
                var relatedSummary = Get(item, ZestCatalogFieldKeys.Summary);
                if (!string.IsNullOrWhiteSpace(relatedSummary))
                {
                    sb.Append("          <p class=\"zest-catalog-card-summary\">");
                    sb.Append(Encode(relatedSummary));
                    sb.Append("</p>\n");
                }

                sb.Append("        </a>\n");
                AppendPriceOrQuote(sb, item, compact: true);
                sb.Append("      </li>\n");
            }

            sb.Append("    </ul>\n  </section>\n");
        }

        sb.Append("              <p class=\"zest-catalog-quote-note\" data-catalog-hook=\"quote\"><a class=\"zest-catalog-quote-cta\" href=\"/teklif?urun=");
        sb.Append(Encode(product.Slug));
        sb.Append("\">Teklif Al</a> — ürün bilgisi forma taşınır.</p>\n");
        sb.Append("            </main>\n");

        return await WrapThemeAsync(theme, sb.ToString(), documentTitle, seo, cancellationToken)
            .ConfigureAwait(false);
    }

    public static IReadOnlyList<string> ParseRelatedSlugs(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            var list = JsonSerializer.Deserialize<List<string>>(json, JsonOptions);
            return (list ?? [])
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => CatalogEntry.NormalizeSlug(s))
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (JsonException)
        {
            return json.Split([',', ';', '|', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(CatalogEntry.NormalizeSlug)
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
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
            assignedZoneHtml: assigned);
        return themePageRenderer.Render(theme, zones, documentTitle: documentTitle, seo: seo);
    }

    private static void AppendMediaHooks(StringBuilder sb, string? pdfUrl, string? videoUrl)
    {
        if (string.IsNullOrWhiteSpace(pdfUrl) && string.IsNullOrWhiteSpace(videoUrl))
            return;

        sb.Append("  <section class=\"zest-catalog-media-hooks\" data-catalog-hook=\"media\" aria-label=\"Doküman ve video\">\n");
        if (!string.IsNullOrWhiteSpace(pdfUrl))
        {
            sb.Append("    <p class=\"zest-catalog-pdf-wrap\">");
            sb.Append("<a class=\"zest-catalog-pdf\" data-catalog-hook=\"pdf\" href=\"");
            sb.Append(Encode(pdfUrl));
            sb.Append("\" rel=\"noopener\" target=\"_blank\" download>PDF katalog</a></p>\n");
        }

        if (!string.IsNullOrWhiteSpace(videoUrl))
        {
            var embedSrc = TryBuildVideoEmbedSrc(videoUrl);
            if (!string.IsNullOrWhiteSpace(embedSrc))
            {
                sb.Append("    <div class=\"zest-catalog-video-embed\" data-catalog-hook=\"video-embed\">\n");
                sb.Append("      <iframe class=\"zest-catalog-video-frame\" src=\"");
                sb.Append(Encode(embedSrc));
                sb.Append("\" title=\"Ürün videosu\" width=\"640\" height=\"360\" loading=\"lazy\" ");
                sb.Append("allow=\"accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture\" ");
                sb.Append("allowfullscreen referrerpolicy=\"strict-origin-when-cross-origin\"></iframe>\n");
                sb.Append("    </div>\n");
            }
            else
            {
                sb.Append("    <p class=\"zest-catalog-video-wrap\">");
                sb.Append("<a class=\"zest-catalog-video\" data-catalog-hook=\"video-link\" href=\"");
                sb.Append(Encode(videoUrl));
                sb.Append("\" rel=\"noopener\" target=\"_blank\">Ürün videosu</a></p>\n");
            }
        }

        sb.Append("  </section>\n");
    }

    /// <summary>
    /// YouTube / Vimeo URL → güvenli embed src; bilinmeyen sağlayıcıda <c>null</c> (link fallback).
    /// </summary>
    public static string? TryBuildVideoEmbedSrc(string? videoUrl)
    {
        if (string.IsNullOrWhiteSpace(videoUrl))
            return null;

        if (!Uri.TryCreate(videoUrl.Trim(), UriKind.Absolute, out var uri))
            return null;

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            return null;

        var host = uri.Host.Trim().ToLowerInvariant();
        if (host is "youtu.be")
        {
            var id = uri.AbsolutePath.Trim('/');
            return string.IsNullOrWhiteSpace(id) ? null : "https://www.youtube-nocookie.com/embed/" + id;
        }

        if (host is "www.youtube.com" or "youtube.com" or "m.youtube.com")
        {
            var id = TryGetQueryValue(uri.Query, "v");
            if (string.IsNullOrWhiteSpace(id)
                && uri.AbsolutePath.StartsWith("/embed/", StringComparison.OrdinalIgnoreCase))
                id = uri.AbsolutePath["/embed/".Length..].Trim('/');
            if (string.IsNullOrWhiteSpace(id)
                && uri.AbsolutePath.StartsWith("/shorts/", StringComparison.OrdinalIgnoreCase))
                id = uri.AbsolutePath["/shorts/".Length..].Trim('/');
            return string.IsNullOrWhiteSpace(id) ? null : "https://www.youtube-nocookie.com/embed/" + id;
        }

        if (host is "vimeo.com" or "www.vimeo.com" or "player.vimeo.com")
        {
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var id = segments.LastOrDefault(s => s.All(char.IsDigit));
            return string.IsNullOrWhiteSpace(id) ? null : "https://player.vimeo.com/video/" + id;
        }

        return null;
    }

    private static string? TryGetQueryValue(string query, string key)
    {
        if (string.IsNullOrEmpty(query))
            return null;

        var trimmed = query.StartsWith('?') ? query[1..] : query;
        foreach (var part in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var idx = part.IndexOf('=');
            var name = idx < 0 ? part : part[..idx];
            if (!string.Equals(Uri.UnescapeDataString(name), key, StringComparison.OrdinalIgnoreCase))
                continue;
            return idx < 0 ? string.Empty : Uri.UnescapeDataString(part[(idx + 1)..]);
        }

        return null;
    }

    private static void AppendCatalogImage(StringBuilder sb, CatalogEntryDocument product, bool compact)
    {
        var image = Get(product, ZestCatalogFieldKeys.Image);
        if (string.IsNullOrWhiteSpace(image))
            return;

        var css = compact ? "zest-catalog-card-media" : "zest-catalog-detail-media";
        var indent = compact ? "        " : "  ";
        sb.Append(indent);
        sb.Append("<img class=\"");
        sb.Append(css);
        sb.Append("\" src=\"");
        sb.Append(Encode(image));
        sb.Append("\" alt=\"");
        sb.Append(Encode(product.Title));
        sb.Append("\" width=\"800\" height=\"600\" loading=\"lazy\" decoding=\"async\" />\n");
    }

    private static void AppendPriceOrQuote(StringBuilder sb, CatalogEntryDocument product, bool compact)
    {
        var show = IsTruthy(Get(product, ZestCatalogFieldKeys.ShowPrice));
        var price = Get(product, ZestCatalogFieldKeys.Price);
        if (show && !string.IsNullOrWhiteSpace(price))
        {
            sb.Append(compact ? "        " : "    ");
            sb.Append("<p class=\"zest-catalog-price\">");
            sb.Append(Encode(price));
            sb.Append(" TL</p>\n");
            return;
        }

        sb.Append(compact ? "        " : "    ");
        sb.Append("<a class=\"zest-catalog-quote-cta\" href=\"/teklif?urun=");
        sb.Append(Encode(product.Slug));
        sb.Append("\">Teklif Al</a>\n");
    }

    private static IReadOnlyList<SpecItem> ParseSpecs(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            var items = JsonSerializer.Deserialize<List<SpecItem>>(json, JsonOptions) ?? [];
            return items
                .Where(i => !string.IsNullOrWhiteSpace(i.Label) && !string.IsNullOrWhiteSpace(i.Value))
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static int ParseSort(CatalogEntryDocument entry)
    {
        var raw = Get(entry, ZestCatalogFieldKeys.SortOrder);
        return int.TryParse(raw, out var n) ? n : 0;
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;

    private static bool IsTruthy(string? value)
        => !string.IsNullOrWhiteSpace(value)
           && (value.Equals("true", StringComparison.OrdinalIgnoreCase)
               || value.Equals("1", StringComparison.Ordinal)
               || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
               || value.Equals("on", StringComparison.OrdinalIgnoreCase));

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private sealed class SpecItem
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
