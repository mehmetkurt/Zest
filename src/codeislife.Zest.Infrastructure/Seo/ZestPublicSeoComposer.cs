using System.Text.Json;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Seo;

/// <summary>
/// Public SEO meta — sayfa/katalog/tema alanlarından title/description/image +
/// Organization/LocalBusiness + Product (+ Offer) + BreadcrumbList JSON-LD.
/// Site adı: organization.name → chrome.brand → çağrı siteName.
/// </summary>
public sealed class ZestPublicSeoComposer(IZestSettings? settings = null) : IZestPublicSeoComposer
{
    private readonly IZestSettings? _settings = settings;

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
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = IsHomePath(path)
            ? ZestJsonLdBuilder.BuildTrail(publicBaseUrl, (name, "/"))
            : ZestJsonLdBuilder.BuildTrail(
                publicBaseUrl,
                ("Ana Sayfa", "/"),
                (page.Title, path));

        return Build(
            title: page.Title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: name,
            ogType: "website",
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForCatalogList(
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string title,
        string? description = null,
        string? imageUrl = null,
        string? siteName = null,
        string? categoryTitle = null,
        string? categoryPath = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var name = siteName ?? theme.Manifest.Name;
        IReadOnlyList<ZestBreadcrumbItem> crumbs;
        if (!string.IsNullOrWhiteSpace(categoryTitle))
        {
            crumbs = ZestJsonLdBuilder.BuildTrail(
                publicBaseUrl,
                ("Ana Sayfa", "/"),
                ("Ürünler", "/urunler"),
                (categoryTitle, string.IsNullOrWhiteSpace(categoryPath) ? path : categoryPath));
        }
        else
        {
            crumbs = ZestJsonLdBuilder.BuildTrail(
                publicBaseUrl,
                ("Ana Sayfa", "/"),
                ("Ürünler", "/urunler"));
        }

        return Build(
            title: title,
            description: FirstNonEmpty(description, theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: imageUrl,
            siteName: name,
            ogType: "website",
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForCatalogProduct(
        CatalogEntryDocument product,
        IZestTheme theme,
        string publicBaseUrl,
        string path,
        string? siteName = null,
        string? categoryTitle = null,
        string? categoryPath = null)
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
        var name = siteName ?? theme.Manifest.Name;

        var segments = new List<(string Name, string? Path)>
        {
            ("Ana Sayfa", "/"),
            ("Ürünler", "/urunler")
        };
        if (!string.IsNullOrWhiteSpace(categoryTitle))
        {
            segments.Add((
                categoryTitle,
                string.IsNullOrWhiteSpace(categoryPath)
                    ? "/urunler?kategori=" + Uri.EscapeDataString(categoryTitle)
                    : categoryPath));
        }

        segments.Add((product.Title, path));
        var crumbs = ZestJsonLdBuilder.BuildTrail(publicBaseUrl, segments.ToArray());

        return Build(
            title: title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: name,
            ogType: "product",
            breadcrumbs: crumbs,
            product: product);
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
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = IsHomePath(path)
            ? ZestJsonLdBuilder.BuildTrail(publicBaseUrl, (name, "/"))
            : ZestJsonLdBuilder.BuildTrail(
                publicBaseUrl,
                ("Ana Sayfa", "/"),
                (title, path));

        return Build(
            title: title,
            description: FirstNonEmpty(description, theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: imageUrl,
            siteName: name,
            ogType: string.IsNullOrWhiteSpace(ogType) ? "website" : ogType.Trim(),
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForProjectList(
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = ZestJsonLdBuilder.BuildTrail(
            publicBaseUrl,
            ("Ana Sayfa", "/"),
            ("Projeler", "/projeler"));
        return Build(
            title: "Projeler",
            description: FirstNonEmpty("Referans kurulumlar ve proje galerisi.", theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: "/projeler",
            imageUrl: null,
            siteName: name,
            ogType: "website",
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForProjectDetail(
        CatalogEntryDocument project,
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(theme);

        var path = "/projeler/" + project.Slug;
        var title = FirstNonEmpty(Get(project, ZestCatalogFieldKeys.SeoTitle), project.Title) ?? project.Title;
        var description = FirstNonEmpty(
            Get(project, ZestCatalogFieldKeys.SeoDescription),
            Get(project, ZestCatalogFieldKeys.Summary),
            theme.Manifest.Description);
        var image = Get(project, ZestCatalogFieldKeys.Image);
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = ZestJsonLdBuilder.BuildTrail(
            publicBaseUrl,
            ("Ana Sayfa", "/"),
            ("Projeler", "/projeler"),
            (project.Title, path));

        return Build(
            title: title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: name,
            ogType: "website",
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForArticleList(
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = ZestJsonLdBuilder.BuildTrail(
            publicBaseUrl,
            ("Ana Sayfa", "/"),
            ("Yazılar", "/yazi"));
        return Build(
            title: "Yazılar",
            description: FirstNonEmpty("Makaleler ve içerik notları.", theme.Manifest.Description),
            publicBaseUrl: publicBaseUrl,
            path: "/yazi",
            imageUrl: null,
            siteName: name,
            ogType: "website",
            breadcrumbs: crumbs,
            product: null);
    }

    public ZestSeoMeta ForArticleDetail(
        CatalogEntryDocument article,
        IZestTheme theme,
        string publicBaseUrl,
        string? siteName = null)
    {
        ArgumentNullException.ThrowIfNull(article);
        ArgumentNullException.ThrowIfNull(theme);

        var path = "/yazi/" + article.Slug;
        var title = FirstNonEmpty(Get(article, ZestCatalogFieldKeys.SeoTitle), article.Title) ?? article.Title;
        var description = FirstNonEmpty(
            Get(article, ZestCatalogFieldKeys.SeoDescription),
            Get(article, ZestCatalogFieldKeys.Summary),
            theme.Manifest.Description);
        var image = Get(article, ZestCatalogFieldKeys.Image);
        var name = siteName ?? theme.Manifest.Name;
        var crumbs = ZestJsonLdBuilder.BuildTrail(
            publicBaseUrl,
            ("Ana Sayfa", "/"),
            ("Yazılar", "/yazi"),
            (article.Title, path));

        return Build(
            title: title,
            description: description,
            publicBaseUrl: publicBaseUrl,
            path: path,
            imageUrl: image,
            siteName: name,
            ogType: "article",
            breadcrumbs: crumbs,
            product: null,
            article: article);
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

    private ZestSeoMeta Build(
        string title,
        string? description,
        string publicBaseUrl,
        string path,
        string? imageUrl,
        string? siteName,
        string ogType,
        IReadOnlyList<ZestBreadcrumbItem> breadcrumbs,
        CatalogEntryDocument? product,
        CatalogEntryDocument? article = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var canonical = ZestPublicUrl.Combine(publicBaseUrl, NormalizePath(path));
        var absoluteImage = string.IsNullOrWhiteSpace(imageUrl)
            ? null
            : ZestPublicUrl.ToAbsolute(publicBaseUrl, imageUrl);
        var orgName = string.IsNullOrWhiteSpace(siteName) ? "Zest" : siteName.Trim();

        var organization = _settings?.GetOrganization();
        var resolvedName = FirstNonEmpty(organization?.Name, _settings?.GetChromeString("brand"), orgName)
                          ?? "Zest";
        var orgDescription = FirstNonEmpty(organization?.Description, description);

        var jsonLd = new List<string>
        {
            ZestJsonLdBuilder.Organization(resolvedName, publicBaseUrl, orgDescription, organization)
        };

        if (product is not null)
        {
            var productLd = ZestJsonLdBuilder.Product(
                product,
                publicBaseUrl,
                path,
                description,
                absoluteImage);
            if (!string.IsNullOrWhiteSpace(productLd))
                jsonLd.Add(productLd);
        }

        if (article is not null)
        {
            var articleLd = ZestJsonLdBuilder.Article(
                article,
                publicBaseUrl,
                path,
                description,
                absoluteImage);
            if (!string.IsNullOrWhiteSpace(articleLd))
                jsonLd.Add(articleLd);
        }

        var crumbLd = ZestJsonLdBuilder.BreadcrumbList(breadcrumbs);
        if (!string.IsNullOrWhiteSpace(crumbLd))
            jsonLd.Add(crumbLd);

        return new ZestSeoMeta
        {
            Title = title.Trim(),
            Description = Truncate(description, 320),
            CanonicalUrl = canonical,
            ImageUrl = string.IsNullOrWhiteSpace(absoluteImage) ? null : absoluteImage,
            SiteName = resolvedName,
            OgType = ogType,
            Breadcrumbs = breadcrumbs,
            JsonLdDocuments = jsonLd
        };
    }

    private static bool IsHomePath(string path)
        => string.IsNullOrWhiteSpace(path) || path == "/";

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
