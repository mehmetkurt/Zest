using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Modules.Contents.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>
/// Phase 8 madde 4 — seed şema ↔ Admin bind ↔ Public anahtar tutarlılığı.
/// Media picker / JSON builder DX madde 5.
/// </summary>
public sealed class CatalogAdminFieldAlignmentTests
{
    [Fact]
    public void Product_seed_includes_media_and_gallery_keys_admin_must_bind()
    {
        var keys = ContentsCatalogTypeSeeds.Product().Fields
            .Select(f => f.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains(ZestCatalogFieldKeys.Image, keys);
        Assert.Contains(ZestCatalogFieldKeys.GalleryJson, keys);
        Assert.Contains(ZestCatalogFieldKeys.OgImage, keys);
        Assert.Contains(ZestCatalogFieldKeys.SpecsJson, keys);
        Assert.Equal(ZestCatalogAliases.Product, ContentsCatalogTypeSeeds.Product().Alias);
    }

    [Fact]
    public void Project_seed_includes_cover_image_and_gallery()
    {
        var keys = ContentsCatalogTypeSeeds.Project().Fields
            .Select(f => f.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains(ZestCatalogFieldKeys.Image, keys);
        Assert.Contains(ZestCatalogFieldKeys.GalleryJson, keys);
    }

    [Fact]
    public void Category_and_article_seed_include_image()
    {
        var categoryKeys = ContentsCatalogTypeSeeds.ProductCategory().Fields
            .Select(f => f.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var articleKeys = ContentsCatalogTypeSeeds.Article().Fields
            .Select(f => f.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains(ZestCatalogFieldKeys.Image, categoryKeys);
        Assert.Contains(ZestCatalogFieldKeys.Image, articleKeys);
    }

    [Fact]
    public void Field_key_constants_match_seed_string_literals()
    {
        Assert.Equal("image", ZestCatalogFieldKeys.Image);
        Assert.Equal("gallery-json", ZestCatalogFieldKeys.GalleryJson);
        Assert.Equal("og-image", ZestCatalogFieldKeys.OgImage);
    }
}
