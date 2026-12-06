using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Studio;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class StudioRelationLookupTests
{
    [Theory]
    [InlineData("page", true)]
    [InlineData("pages", true)]
    [InlineData("product", false)]
    [InlineData(null, false)]
    public void IsPageTarget_detects_page_aliases(string? relation, bool expected) =>
        Assert.Equal(expected, StudioRelationLookup.IsPageTarget(relation));

    [Fact]
    public void CatalogTypeFilter_maps_known_aliases()
    {
        Assert.Equal(
            ZestCatalogAliases.ProductCategory,
            StudioRelationLookup.CatalogTypeFilter("product-category"));
        Assert.Equal(
            ZestCatalogAliases.Product,
            StudioRelationLookup.CatalogTypeFilter("products"));
        Assert.Null(StudioRelationLookup.CatalogTypeFilter("page"));
        Assert.Null(StudioRelationLookup.CatalogTypeFilter("catalog"));
        Assert.Equal("custom-ct", StudioRelationLookup.CatalogTypeFilter("custom-ct"));
    }

    [Fact]
    public void RelatedPathSuggestions_product_includes_catalog_keys()
    {
        var paths = StudioRelationLookup.RelatedPathSuggestions("product");
        Assert.Contains("product.title", paths);
        Assert.Contains($"product.{ZestCatalogFieldKeys.Sku}", paths);
        Assert.DoesNotContain(paths, p => p.Contains("x_studio", StringComparison.Ordinal));
    }

    [Fact]
    public void RelatedPathSuggestions_page_paths()
    {
        var paths = StudioRelationLookup.RelatedPathSuggestions("page");
        Assert.Contains("page.slug", paths);
    }
}
