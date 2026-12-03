using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Infrastructure.Canvas;

/// <summary>
/// Builtin pattern id mirror (FE <c>BUILTIN_CANVAS_PATTERNS</c>).
/// Paket contribution host tarafı: ileride JSON seed; marketplace OUT.
/// </summary>
public sealed class StubZestCanvasPatternCatalog : IZestCanvasPatternCatalog
{
    private readonly IReadOnlyList<ZestCanvasPatternInfo> _patterns =
    [
        new()
        {
            Id = "hero-tiles",
            Label = "Hero + kategoriler",
            Description = "Hero slideshow + category-tiles satırı",
            Source = "builtin"
        },
        new()
        {
            Id = "catalog-cta",
            Label = "Katalog + CTA",
            Description = "product-grid + teklif quote-form",
            Source = "builtin"
        },
        new()
        {
            Id = "faq-quote",
            Label = "SSS + teklif",
            Description = "faq + quote-form satırı",
            Source = "builtin"
        },
        new()
        {
            Id = "testimonial-trust",
            Label = "Referans + güven",
            Description = "testimonial + trust-counters",
            Source = "builtin"
        },
        new()
        {
            Id = "project-gallery-cta",
            Label = "Projeler + CTA",
            Description = "project-gallery + teklif quote-form",
            Source = "builtin"
        },
        new()
        {
            Id = "article-list-stub",
            Label = "Yazı listesi (stub)",
            Description = "heading + text stub → /yazi",
            Source = "builtin"
        },
    ];

    public IReadOnlyList<ZestCanvasPatternInfo> Patterns => _patterns;

    public ZestCanvasPatternInfo? Find(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        return _patterns.FirstOrDefault(p =>
            string.Equals(p.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
