using System.Globalization;
using System.Text.Json;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.ProductGrid;

/// <summary>
/// Ürün ızgarası — <c>product-grid</c> Public HTML.
/// Seçili kartlar (config/settings) veya isteğe bağlı <c>queryMode</c> ile canlı katalog;
/// <c>show-price</c> saygısı; CTA → <c>/teklif?urun=</c>; sepet yok.
/// </summary>
public sealed class ProductGridWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    private readonly ICatalogStore? _catalog;

    public ProductGridWidgetStrategy()
        : this(null, null, null)
    {
    }

    public ProductGridWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null,
        ICatalogStore? catalog = null)
        : base(templates, settings)
    {
        _catalog = catalog;
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Ürünler");
        var lead = ConfigOrDefault(configJson, "lead");
        var viewAllLabel = ConfigOrDefault(configJson, "viewAllLabel", "Tümü");
        var query = ReadQueryOptions(configJson);
        var viewAllHref = query.Enabled
            ? CatalogProductQuery.BuildListPath(query.CategorySlug, query.Search, query.Sort)
            : ConfigOrDefault(configJson, "viewAllHref", "/urunler");
        var products = ReadProducts(configJson, query);

        var leadHtml = string.IsNullOrWhiteSpace(lead)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".lead",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["lead"] = Encode(lead)
                });

        var viewAllHtml = string.IsNullOrWhiteSpace(viewAllHref)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".view-all",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["href"] = Encode(viewAllHref),
                    ["label"] = Encode(string.IsNullOrWhiteSpace(viewAllLabel) ? "Tümü" : viewAllLabel)
                });

        var itemTokens = new List<IReadOnlyDictionary<string, string>>(products.Count);
        for (var i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var slug = string.IsNullOrWhiteSpace(product.Slug) ? string.Empty : product.Slug.Trim();
            var href = string.IsNullOrWhiteSpace(slug) ? "#" : "/urunler/" + slug;

            var mediaTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["src"] = Encode(product.ImageSrc),
                ["alt"] = Encode(string.IsNullOrWhiteSpace(product.ImageAlt) ? product.Title : product.ImageAlt)
            };
            var media = string.IsNullOrWhiteSpace(product.ImageSrc)
                ? RenderPartial(WidgetType + ".media-empty", mediaTokens)
                : RenderPartial(WidgetType + ".media", mediaTokens);

            var summaryHtml = string.IsNullOrWhiteSpace(product.Summary)
                ? string.Empty
                : RenderPartial(
                    WidgetType + ".summary",
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["summary"] = Encode(product.Summary)
                    });

            var priceOrCta = BuildPriceOrQuote(product, slug);

            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(CultureInfo.InvariantCulture),
                ["href"] = Encode(href),
                ["title"] = Encode(product.Title),
                ["media"] = media,
                ["summaryHtml"] = summaryHtml,
                ["priceOrCta"] = priceOrCta
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["viewAllHtml"] = viewAllHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private string BuildPriceOrQuote(ProductCard product, string slug)
    {
        if (product.ShowPrice && !string.IsNullOrWhiteSpace(product.Price))
        {
            return RenderPartial(
                WidgetType + ".price",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["price"] = Encode(product.Price)
                });
        }

        var quoteHref = string.IsNullOrWhiteSpace(slug)
            ? "/teklif"
            : "/teklif?urun=" + Uri.EscapeDataString(slug);

        return RenderPartial(
            WidgetType + ".quote-cta",
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["href"] = Encode(quoteHref),
                ["label"] = Encode("Teklif Al")
            });
    }

    private IReadOnlyList<ProductCard> ReadProducts(string? configJson, QueryOptions query)
    {
        if (query.Enabled && _catalog is not null)
        {
            var fromCatalog = QueryCatalog(query);
            if (fromCatalog.Count > 0 || query.Enabled)
                return fromCatalog;
        }

        var fromConfig = TryParseProducts(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<ProductCard>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "products"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var card = ParseProductObject(el);
            if (card is not null)
                list.Add(card.Value);
        }

        return list;
    }

    private IReadOnlyList<ProductCard> QueryCatalog(QueryOptions query)
    {
        if (_catalog is null)
            return [];

        try
        {
            var products = _catalog
                .ListAsync(ZestCatalogAliases.Product, publishedOnly: true)
                .GetAwaiter()
                .GetResult();
            var filtered = CatalogProductQuery.Apply(products, query.CategorySlug, query.Search, query.Sort);
            if (query.Limit > 0 && filtered.Count > query.Limit)
                filtered = filtered.Take(query.Limit).ToList();

            return filtered.Select(ToCard).ToList();
        }
        catch
        {
            // Widget render exception fırlatmaz — boş / fallback.
            return [];
        }
    }

    private static ProductCard ToCard(CatalogEntryDocument entry)
    {
        entry.Values.TryGetValue(ZestCatalogFieldKeys.Summary, out var summary);
        entry.Values.TryGetValue(ZestCatalogFieldKeys.Image, out var image);
        entry.Values.TryGetValue(ZestCatalogFieldKeys.Price, out var price);
        entry.Values.TryGetValue(ZestCatalogFieldKeys.ShowPrice, out var showPrice);
        return new ProductCard(
            entry.Title,
            entry.Slug,
            summary ?? string.Empty,
            image ?? string.Empty,
            entry.Title,
            price ?? string.Empty,
            IsTruthy(showPrice));
    }

    private static QueryOptions ReadQueryOptions(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return QueryOptions.Disabled;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return QueryOptions.Disabled;

            var root = doc.RootElement;
            var enabled = IsTruthy(WidgetConfigReader.GetObjectString(root, "queryMode")
                                   ?? WidgetConfigReader.GetObjectString(root, "query-mode"));
            if (!enabled)
                return QueryOptions.Disabled;

            var limitRaw = WidgetConfigReader.GetObjectString(root, "limit") ?? "6";
            _ = int.TryParse(limitRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var limit);
            if (limit <= 0)
                limit = 6;

            return new QueryOptions(
                Enabled: true,
                CategorySlug: WidgetConfigReader.GetObjectString(root, "kategori")
                              ?? WidgetConfigReader.GetObjectString(root, "categorySlug"),
                Search: WidgetConfigReader.GetObjectString(root, "q")
                        ?? WidgetConfigReader.GetObjectString(root, "search"),
                Sort: WidgetConfigReader.GetObjectString(root, "sirala")
                      ?? WidgetConfigReader.GetObjectString(root, "sort"),
                Limit: limit);
        }
        catch (JsonException)
        {
            return QueryOptions.Disabled;
        }
    }

    private static List<ProductCard> TryParseProducts(string? configJson)
    {
        var list = new List<ProductCard>();
        if (string.IsNullOrWhiteSpace(configJson))
            return list;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return list;

            if (doc.RootElement.TryGetProperty("products", out var productsEl) &&
                productsEl.ValueKind == JsonValueKind.Array)
            {
                list.AddRange(ParseProductArray(productsEl));
                if (list.Count > 0)
                    return list;
            }

            if (doc.RootElement.TryGetProperty("productsJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var productsDoc = JsonDocument.Parse(raw);
                    if (productsDoc.RootElement.ValueKind == JsonValueKind.Array)
                        list.AddRange(ParseProductArray(productsDoc.RootElement));
                }
            }
        }
        catch (JsonException)
        {
            // güvenli fallback → settings
        }

        return list;
    }

    private static List<ProductCard> ParseProductArray(JsonElement array)
    {
        var list = new List<ProductCard>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var card = ParseProductObject(el);
            if (card is not null)
                list.Add(card.Value);
        }

        return list;
    }

    private static ProductCard? ParseProductObject(JsonElement el)
    {
        var title = WidgetConfigReader.GetObjectString(el, "title") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title))
            return null;

        return new ProductCard(
            title,
            WidgetConfigReader.GetObjectString(el, "slug") ?? string.Empty,
            WidgetConfigReader.GetObjectString(el, "summary") ?? string.Empty,
            WidgetConfigReader.GetObjectString(el, "imageSrc") ?? string.Empty,
            WidgetConfigReader.GetObjectString(el, "imageAlt") ?? title,
            WidgetConfigReader.GetObjectString(el, "price") ?? string.Empty,
            IsTruthy(WidgetConfigReader.GetObjectString(el, "showPrice")
                     ?? WidgetConfigReader.GetObjectString(el, "show-price")));
    }

    private static bool IsTruthy(string? value)
        => !string.IsNullOrWhiteSpace(value)
           && (value.Equals("true", StringComparison.OrdinalIgnoreCase)
               || value.Equals("1", StringComparison.Ordinal)
               || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
               || value.Equals("on", StringComparison.OrdinalIgnoreCase));

    private readonly record struct ProductCard(
        string Title,
        string Slug,
        string Summary,
        string ImageSrc,
        string ImageAlt,
        string Price,
        bool ShowPrice);

    private sealed record QueryOptions(
        bool Enabled,
        string? CategorySlug,
        string? Search,
        string? Sort,
        int Limit)
    {
        public static QueryOptions Disabled { get; } = new(false, null, null, null, 0);
    }
}
