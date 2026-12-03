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
            sb.Append("  <section class=\"zest-catalog-specs\" aria-label=\"Teknik özellikler\">\n");
            sb.Append("    <h2>Teknik özellikler</h2>\n    <dl>\n");
            foreach (var spec in specs)
            {
                sb.Append("      <div><dt>");
                sb.Append(Encode(spec.Label));
                sb.Append("</dt><dd>");
                sb.Append(Encode(spec.Value));
                sb.Append("</dd></div>\n");
            }

            sb.Append("    </dl>\n  </section>\n");
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            sb.Append("  <section class=\"zest-catalog-body\">\n    <p>");
            sb.Append(Encode(body));
            sb.Append("</p>\n  </section>\n");
        }

        if (!string.IsNullOrWhiteSpace(pdfUrl) || !string.IsNullOrWhiteSpace(videoUrl))
        {
            sb.Append("  <section class=\"zest-catalog-media-hooks\" aria-label=\"Medya\">\n");
            if (!string.IsNullOrWhiteSpace(pdfUrl))
            {
                sb.Append("    <a class=\"zest-catalog-pdf\" href=\"");
                sb.Append(Encode(pdfUrl));
                sb.Append("\" rel=\"noopener\" target=\"_blank\">PDF katalog</a>\n");
            }

            if (!string.IsNullOrWhiteSpace(videoUrl))
            {
                sb.Append("    <a class=\"zest-catalog-video\" href=\"");
                sb.Append(Encode(videoUrl));
                sb.Append("\" rel=\"noopener\" target=\"_blank\">Ürün videosu</a>\n");
            }

            sb.Append("  </section>\n");
        }

        if (related.Count > 0)
        {
            sb.Append("  <section class=\"zest-catalog-related\" aria-label=\"İlgili ürünler\">\n");
            sb.Append("    <h2>İlgili ürünler</h2>\n    <ul class=\"zest-catalog-grid zest-catalog-grid--related\">\n");
            foreach (var item in related)
            {
                sb.Append("      <li class=\"zest-catalog-card\"><a href=\"/urunler/");
                sb.Append(Encode(item.Slug));
                sb.Append("\">");
                sb.Append(Encode(item.Title));
                sb.Append("</a></li>\n");
            }

            sb.Append("    </ul>\n  </section>\n");
        }

        sb.Append("              <p class=\"zest-catalog-quote-note\"><a class=\"zest-catalog-quote-cta\" href=\"/teklif?urun=");
        sb.Append(Encode(product.Slug));
        sb.Append("\">Teklif Al</a> — ürün bilgisi forma taşınır. FloatingContact (tel+WA) ayrı kalır.</p>\n");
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
