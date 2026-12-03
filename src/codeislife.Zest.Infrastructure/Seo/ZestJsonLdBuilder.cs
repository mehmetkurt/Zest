using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;

namespace codeislife.Zest.Infrastructure.Seo;

/// <summary>
/// Public JSON-LD üretici — Organization/LocalBusiness, Product (+ Offer), Article, BreadcrumbList.
/// Ham SSR script; JS-lazy yok.
/// </summary>
public static class ZestJsonLdBuilder
{
    private static readonly JsonSerializerOptions SerializeOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false
    };

    public static string Organization(
        string siteName,
        string publicBaseUrl,
        string? description = null,
        ZestOrganizationSettings? organization = null)
    {
        var url = NormalizeBase(publicBaseUrl);
        var name = FirstNonEmpty(organization?.Name, siteName) ?? "Zest";
        var node = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = new JsonArray("Organization", "LocalBusiness"),
            ["name"] = name,
            ["url"] = url
        };

        var desc = FirstNonEmpty(organization?.Description, description);
        if (!string.IsNullOrWhiteSpace(desc))
            node["description"] = desc.Trim();

        if (!string.IsNullOrWhiteSpace(organization?.Telephone))
            node["telephone"] = organization!.Telephone!.Trim();
        if (!string.IsNullOrWhiteSpace(organization?.Email))
            node["email"] = organization!.Email!.Trim();
        if (!string.IsNullOrWhiteSpace(organization?.LogoUrl))
            node["logo"] = ZestPublicUrl.ToAbsolute(publicBaseUrl, organization!.LogoUrl);

        if (organization?.Address is { } address)
        {
            var addr = new JsonObject { ["@type"] = "PostalAddress" };
            var hasAddr = false;
            if (!string.IsNullOrWhiteSpace(address.StreetAddress))
            {
                addr["streetAddress"] = address.StreetAddress.Trim();
                hasAddr = true;
            }

            if (!string.IsNullOrWhiteSpace(address.AddressLocality))
            {
                addr["addressLocality"] = address.AddressLocality.Trim();
                hasAddr = true;
            }

            if (!string.IsNullOrWhiteSpace(address.AddressRegion))
            {
                addr["addressRegion"] = address.AddressRegion.Trim();
                hasAddr = true;
            }

            if (!string.IsNullOrWhiteSpace(address.PostalCode))
            {
                addr["postalCode"] = address.PostalCode.Trim();
                hasAddr = true;
            }

            if (!string.IsNullOrWhiteSpace(address.AddressCountry))
            {
                addr["addressCountry"] = address.AddressCountry.Trim();
                hasAddr = true;
            }

            if (hasAddr)
                node["address"] = addr;
        }

        if (organization?.SameAs is { Count: > 0 } sameAs)
        {
            var arr = new JsonArray();
            foreach (var link in sameAs)
            {
                if (!string.IsNullOrWhiteSpace(link))
                    arr.Add(link.Trim());
            }

            if (arr.Count > 0)
                node["sameAs"] = arr;
        }

        return node.ToJsonString(SerializeOptions);
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return null;
    }

    public static string? Product(
        CatalogEntryDocument product,
        string publicBaseUrl,
        string path,
        string? description = null,
        string? imageUrl = null)
    {
        ArgumentNullException.ThrowIfNull(product);

        var url = ZestPublicUrl.Combine(publicBaseUrl, path);
        var node = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Product",
            ["name"] = product.Title,
            ["url"] = url
        };

        if (!string.IsNullOrWhiteSpace(description))
            node["description"] = description.Trim();

        var absoluteImage = string.IsNullOrWhiteSpace(imageUrl)
            ? null
            : ZestPublicUrl.ToAbsolute(publicBaseUrl, imageUrl);
        if (!string.IsNullOrWhiteSpace(absoluteImage))
            node["image"] = absoluteImage;

        var sku = Get(product, ZestCatalogFieldKeys.Sku);
        if (!string.IsNullOrWhiteSpace(sku))
            node["sku"] = sku.Trim();

        if (ShouldEmitOffer(product, out var price))
        {
            node["offers"] = new JsonObject
            {
                ["@type"] = "Offer",
                ["url"] = url,
                ["priceCurrency"] = "TRY",
                ["price"] = price,
                ["availability"] = "https://schema.org/InStock"
            };
        }

        return node.ToJsonString(SerializeOptions);
    }

    public static string? Article(
        CatalogEntryDocument article,
        string publicBaseUrl,
        string path,
        string? description = null,
        string? imageUrl = null)
    {
        ArgumentNullException.ThrowIfNull(article);

        var url = ZestPublicUrl.Combine(publicBaseUrl, path);
        var node = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Article",
            ["headline"] = article.Title,
            ["url"] = url
        };

        if (!string.IsNullOrWhiteSpace(description))
            node["description"] = description.Trim();

        var absoluteImage = string.IsNullOrWhiteSpace(imageUrl)
            ? null
            : ZestPublicUrl.ToAbsolute(publicBaseUrl, imageUrl);
        if (!string.IsNullOrWhiteSpace(absoluteImage))
            node["image"] = absoluteImage;

        if (article.CreatedAtUtc != default)
            node["datePublished"] = article.CreatedAtUtc.UtcDateTime.ToString("o", CultureInfo.InvariantCulture);
        if (article.UpdatedAtUtc != default)
            node["dateModified"] = article.UpdatedAtUtc.UtcDateTime.ToString("o", CultureInfo.InvariantCulture);

        return node.ToJsonString(SerializeOptions);
    }

    public static string? BreadcrumbList(IReadOnlyList<ZestBreadcrumbItem> items)
    {
        if (items is null || items.Count == 0)
            return null;

        var list = new JsonArray();
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (string.IsNullOrWhiteSpace(item.Name))
                continue;

            var element = new JsonObject
            {
                ["@type"] = "ListItem",
                ["position"] = i + 1,
                ["name"] = item.Name.Trim()
            };
            if (!string.IsNullOrWhiteSpace(item.Url))
                element["item"] = item.Url.Trim();

            list.Add(element);
        }

        if (list.Count == 0)
            return null;

        var node = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BreadcrumbList",
            ["itemListElement"] = list
        };
        return node.ToJsonString(SerializeOptions);
    }

    public static IReadOnlyList<ZestBreadcrumbItem> BuildTrail(
        string publicBaseUrl,
        params (string Name, string? Path)[] segments)
    {
        ArgumentNullException.ThrowIfNull(segments);
        var list = new List<ZestBreadcrumbItem>(segments.Length);
        foreach (var (name, path) in segments)
        {
            if (string.IsNullOrWhiteSpace(name))
                continue;
            list.Add(new ZestBreadcrumbItem
            {
                Name = name.Trim(),
                Url = string.IsNullOrWhiteSpace(path)
                    ? null
                    : ZestPublicUrl.Combine(publicBaseUrl, path)
            });
        }

        return list;
    }

    public static string RenderBreadcrumbHtml(IReadOnlyList<ZestBreadcrumbItem> items)
    {
        if (items is null || items.Count == 0)
            return string.Empty;

        var sb = new System.Text.StringBuilder();
        sb.Append("<nav class=\"zest-breadcrumb\" aria-label=\"Breadcrumb\">\n");
        sb.Append("  <ol class=\"zest-breadcrumb__list\">\n");
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var isLast = i == items.Count - 1;
            sb.Append("    <li class=\"zest-breadcrumb__item");
            if (isLast)
                sb.Append(" is-current");
            sb.Append("\">");
            if (!isLast && !string.IsNullOrWhiteSpace(item.Url))
            {
                sb.Append("<a class=\"zest-breadcrumb__link\" href=\"");
                sb.Append(Encode(item.Url!));
                sb.Append("\">");
                sb.Append(Encode(item.Name));
                sb.Append("</a>");
            }
            else
            {
                sb.Append("<span class=\"zest-breadcrumb__current\"");
                if (isLast)
                    sb.Append(" aria-current=\"page\"");
                sb.Append('>');
                sb.Append(Encode(item.Name));
                sb.Append("</span>");
            }

            sb.Append("</li>\n");
        }

        sb.Append("  </ol>\n</nav>\n");
        return sb.ToString();
    }

    private static bool ShouldEmitOffer(CatalogEntryDocument product, out string price)
    {
        price = Get(product, ZestCatalogFieldKeys.Price)?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(price))
            return false;

        var show = Get(product, ZestCatalogFieldKeys.ShowPrice);
        var truthy = !string.IsNullOrWhiteSpace(show)
                     && (show.Equals("true", StringComparison.OrdinalIgnoreCase)
                         || show.Equals("1", StringComparison.Ordinal)
                         || show.Equals("yes", StringComparison.OrdinalIgnoreCase)
                         || show.Equals("on", StringComparison.OrdinalIgnoreCase));
        if (!truthy)
            return false;

        // normalize decimal separator for schema
        if (decimal.TryParse(price.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var n))
            price = n.ToString(CultureInfo.InvariantCulture);

        return true;
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;

    private static string NormalizeBase(string publicBaseUrl)
    {
        var bas = (publicBaseUrl ?? string.Empty).TrimEnd('/');
        return string.IsNullOrWhiteSpace(bas) ? "/" : bas + "/";
    }

    private static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal);
}
