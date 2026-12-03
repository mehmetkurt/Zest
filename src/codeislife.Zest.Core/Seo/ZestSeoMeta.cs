namespace codeislife.Zest.Core.Seo;

/// <summary>
/// Public HTML head SEO — title/description/canonical + Open Graph / Twitter +
/// JSON-LD script gövdeleri + breadcrumb (HTML chrome + <c>BreadcrumbList</c>).
/// </summary>
public sealed class ZestSeoMeta
{
    public required string Title { get; init; }

    public string? Description { get; init; }

    /// <summary>Mutlak canonical URL.</summary>
    public string? CanonicalUrl { get; init; }

    /// <summary>Mutlak veya kök-göreli OG/Twitter görsel URL.</summary>
    public string? ImageUrl { get; init; }

    public string? SiteName { get; init; }

    /// <summary>OG type — varsayılan <c>website</c>; ürün için <c>product</c>.</summary>
    public string OgType { get; init; } = "website";

    /// <summary>
    /// Breadcrumb zinciri (Home → … → sayfa). Tema chrome HTML + JSON-LD <c>BreadcrumbList</c>.
    /// </summary>
    public IReadOnlyList<ZestBreadcrumbItem> Breadcrumbs { get; init; } = [];

    /// <summary>
    /// Ham JSON-LD nesne metinleri (<c>application/ld+json</c> script gövdesi; SSR, JS-lazy yok).
    /// </summary>
    public IReadOnlyList<string> JsonLdDocuments { get; init; } = [];
}
