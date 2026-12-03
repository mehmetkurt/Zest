using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.ProductGrid;

/// <summary>
/// Ürün ızgarası — <c>product-grid</c> Public HTML.
/// Seçili kartlar (config/settings); <c>show-price</c> saygısı; CTA → <c>/teklif?urun=</c>; sepet yok.
/// </summary>
public sealed class ProductGridWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public ProductGridWidgetStrategy()
        : this(null, null)
    {
    }

    public ProductGridWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Ürünler");
        var lead = ConfigOrDefault(configJson, "lead");
        var viewAllLabel = ConfigOrDefault(configJson, "viewAllLabel", "Tümü");
        var viewAllHref = ConfigOrDefault(configJson, "viewAllHref", "/urunler");
        var products = ReadProducts(configJson);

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
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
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

    private IReadOnlyList<ProductCard> ReadProducts(string? configJson)
    {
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
}
