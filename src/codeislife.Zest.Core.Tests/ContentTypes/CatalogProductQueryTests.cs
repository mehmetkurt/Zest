using codeislife.Zest.Core.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>Katalog discovery — arama / kategori / sıralama.</summary>
public sealed class CatalogProductQueryTests
{
    [Theory]
    [InlineData(null, CatalogProductQuery.SortDate)]
    [InlineData("", CatalogProductQuery.SortDate)]
    [InlineData("tarih", CatalogProductQuery.SortDate)]
    [InlineData("date", CatalogProductQuery.SortDate)]
    [InlineData("ad", CatalogProductQuery.SortName)]
    [InlineData("name", CatalogProductQuery.SortName)]
    [InlineData("sort-order", CatalogProductQuery.SortOrder)]
    [InlineData("sira", CatalogProductQuery.SortOrder)]
    public void NormalizeSort_maps_aliases(string? input, string expected)
        => Assert.Equal(expected, CatalogProductQuery.NormalizeSort(input));

    [Fact]
    public void Apply_filters_by_category_and_search()
    {
        var products = SampleProducts();
        var filtered = CatalogProductQuery.Apply(products, categorySlug: "alpha", search: "yem");
        Assert.Single(filtered);
        Assert.Equal("ornek-yemlik", filtered[0].Slug);
    }

    [Fact]
    public void Apply_search_matches_sku()
    {
        var products = SampleProducts();
        var filtered = CatalogProductQuery.Apply(products, search: "SUL-002");
        Assert.Single(filtered);
        Assert.Equal("ornek-suluk", filtered[0].Slug);
    }

    [Fact]
    public void Apply_sort_by_name()
    {
        var products = SampleProducts();
        var sorted = CatalogProductQuery.Apply(products, sort: "ad");
        Assert.Equal(["Beta Kart", "Örnek Suluk", "Örnek Yemlik"], sorted.Select(p => p.Title).ToArray());
    }

    [Fact]
    public void Apply_sort_by_sort_order()
    {
        var products = SampleProducts();
        var sorted = CatalogProductQuery.Apply(products, sort: "sort-order");
        Assert.Equal(["ornek-yemlik", "ornek-suluk", "beta-kart"], sorted.Select(p => p.Slug).ToArray());
    }

    [Fact]
    public void Apply_sort_by_date_default_desc()
    {
        var products = SampleProducts();
        var sorted = CatalogProductQuery.Apply(products, sort: "tarih");
        Assert.Equal("beta-kart", sorted[0].Slug);
        Assert.Equal("ornek-suluk", sorted[^1].Slug);
    }

    [Fact]
    public void BuildListPath_canonical_keeps_only_category()
    {
        Assert.Equal("/urunler", CatalogProductQuery.BuildListPath(" ", "q", "ad", forCanonical: true));
        Assert.Equal(
            "/urunler?kategori=alpha",
            CatalogProductQuery.BuildListPath("alpha", "yem", "ad", forCanonical: true));
    }

    [Fact]
    public void BuildListPath_preserves_discovery_query()
    {
        Assert.Equal(
            "/urunler?kategori=alpha&q=yem&sirala=ad",
            CatalogProductQuery.BuildListPath("alpha", "yem", "ad"));
        Assert.Equal("/urunler?q=yem", CatalogProductQuery.BuildListPath(null, "yem", "tarih"));
    }

    private static IReadOnlyList<CatalogEntryDocument> SampleProducts() =>
    [
        Entry(
            "Örnek Yemlik",
            "ornek-yemlik",
            "alpha",
            "Galvaniz yemlik",
            "UY-YEM-001",
            "10",
            updated: DateTimeOffset.Parse("2026-01-01T00:00:00Z")),
        Entry(
            "Örnek Suluk",
            "ornek-suluk",
            "beta",
            "Otomatik suluk",
            "UY-SUL-002",
            "20",
            updated: DateTimeOffset.Parse("2025-12-01T00:00:00Z")),
        Entry(
            "Beta Kart",
            "beta-kart",
            "alpha",
            "Diğer",
            "BK-1",
            "30",
            updated: DateTimeOffset.Parse("2026-06-01T00:00:00Z"))
    ];

    private static CatalogEntryDocument Entry(
        string title,
        string slug,
        string category,
        string summary,
        string sku,
        string sortOrder,
        DateTimeOffset updated) => new()
    {
        Id = Guid.NewGuid(),
        ContentTypeAlias = ZestCatalogAliases.Product,
        Title = title,
        Slug = slug,
        IsPublished = true,
        CreatedAtUtc = updated.AddDays(-1),
        UpdatedAtUtc = updated,
        Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [ZestCatalogFieldKeys.CategorySlug] = category,
            [ZestCatalogFieldKeys.Summary] = summary,
            [ZestCatalogFieldKeys.Sku] = sku,
            [ZestCatalogFieldKeys.SortOrder] = sortOrder
        }
    };
}
