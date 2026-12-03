namespace codeislife.Zest.Core.Seo;

/// <summary>
/// Public HTML head SEO — title/description/canonical + Open Graph / Twitter.
/// JSON-LD / breadcrumb OUT (sonraki polish).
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
}
