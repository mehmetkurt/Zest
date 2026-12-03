using System.Text.Json;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Seo;

/// <summary>
/// Public SEO meta — sayfa/katalog/tema alanlarından title/description/image + robots.txt.
/// </summary>
public sealed class ZestPublicSeoComposer : IZestPublicSeoComposer
{
    public ZestSeoMeta ForLivePage(
        DynamicPageDocument page,
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(theme);

        var fromCanvas = ExtractFromCanvas(page.LiveRows);
        var description = FirstNonEmpty(fromCanvas.Description, theme.Manifest.Description);
        var image = FirstNonEmpty(fromCanvas.ImageUrl, null);

        return Build(
            title: page.Title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: siteName ?? theme.Manifest.Name,
            ogType: "website");
    }

    public ZestSeoMeta ForCatalogList(
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string title,
        string? description = null,
        string? imageUrl = null,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        return Build(
            title: title,
            description: FirstNonEmpty(description, theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: imageUrl,
            siteName: siteName ?? theme.Manifest.Name,
            ogType: "website");
    }

    public ZestSeoMeta ForCatalogProduct(
        CatalogEntryDocument product,
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(theme);

        var seoTitle = Get(product, ZestCatalogFieldKeys.SeoTitle);
        var title = FirstNonEmpty(seoTitle, product.Title) ?? product.Title;
        var description = FirstNonEmpty(
            Get(product, ZestCatalogFieldKeys.SeoDescription),
            Get(product, ZestCatalogFieldKeys.Summary),
            theme.Manifest.Description);
        var image = FirstNonEmpty(
            Get(product, ZestCatalogFieldKeys.OgImage),
            Get(product, ZestCatalogFieldKeys.Image));

        return Build(
            title: title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: siteName ?? theme.Manifest.Name,
            ogType: "product");
    }

    public ZestSeoMeta ForSimple(
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string title,
        string? description = null,
        string? imageUrl = null,
        string? siteName = null,
        string ogType = "website")
    {
        ArgumentNullException.ThrowIfNull(theme);
        return Build(
            title: title,
            description: FirstNonEmpty(description, theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: imageUrl,
            siteName: siteName ?? theme.Manifest.Name,
            ogType: string.IsNullOrWhiteSpace(ogType) ? "website" : ogType.Trim());
    }

    public string BuildRobotsTxt(string publicBaseUrl)
    {
        var sitemap = ZestPublicUrl.Combine(publicBaseUrl, "/sitemap.xml");
        return
            $"""
            User-agent: *
            Allow: /
            Disallow: /_zest/
            Disallow: /api/
            Disallow: /admin/
            Disallow: /hubs/

            Sitemap: {sitemap}

            """;
    }

    private static ZestSeoMeta Build(
        string title,
        string? description,
        string publicBaseUrl,
        string path,
        string? imageUrl,
        string? siteName,
        string ogType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var canonical = ZestPublicUrl.Combine(publicBaseUrl, NormalizePath(path));
        var absoluteImage = string.IsNullOrWhiteSpace(imageUrl)
            ? null
            : ZestPublicUrl.ToAbsolute(publicBaseUrl, imageUrl);

        return new ZestSeoMeta
        {
            Title = title.Trim(),
            Description = Truncate(description, 320),
            CanonicalUrl = canonical,
            ImageUrl = string.IsNullOrWhiteSpace(absoluteImage) ? null : absoluteImage,
            SiteName = string.IsNullOrWhiteSpace(siteName) ? null : siteName.Trim(),
            OgType = ogType
        };
    }

    private static (string? Description, string? ImageUrl) ExtractFromCanvas(IReadOnlyList<CanvasRow>? rows)
    {
        if (rows is null || rows.Count == 0)
            return (null, null);

        string? description = null;
        string? image = null;

        foreach (var widget in EnumerateWidgets(rows))
        {
            if (string.Equals(widget.Type, "hero-slideshow", StringComparison.OrdinalIgnoreCase))
            {
                description ??= ReadJsonString(widget.ConfigJson, "support")
                                ?? ReadJsonString(widget.ConfigJson, "headline");
                image ??= ReadJsonString(widget.ConfigJson, "src");
            }
            else if (string.Equals(widget.Type, "text", StringComparison.OrdinalIgnoreCase))
            {
                description ??= ReadJsonString(widget.ConfigJson, "text");
            }
            else if (string.Equals(widget.Type, "image", StringComparison.OrdinalIgnoreCase))
            {
                image ??= ReadJsonString(widget.ConfigJson, "src");
            }

            if (!string.IsNullOrWhiteSpace(description) && !string.IsNullOrWhiteSpace(image))
                break;
        }

        return (Truncate(description, 320), image);
    }

    private static IEnumerable<CanvasWidget> EnumerateWidgets(IReadOnlyList<CanvasRow> rows)
    {
        foreach (var row in rows)
        {
            foreach (var cell in row.Cells)
            {
                foreach (var widget in cell.Widgets)
                {
                    yield return widget;
                    if (widget.NestedRows is { Count: > 0 } nested)
                    {
                        foreach (var nestedWidget in EnumerateWidgets(nested))
                            yield return nestedWidget;
                    }
                }
            }
        }
    }

    private static string? ReadJsonString(string? configJson, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            if (!doc.RootElement.TryGetProperty(propertyName, out var prop))
                return null;
            return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.ToString();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return null;
    }

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || path == "/")
            return "/";
        return path.StartsWith('/') ? path : "/" + path;
    }

    private static string? Truncate(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        var trimmed = value.Trim();
        if (trimmed.Length <= max)
            return trimmed;
        return trimmed[..(max - 1)].TrimEnd() + "…";
    }
}
