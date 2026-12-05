using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Modules.Contents.ContentTypes;

/// <summary>
/// Contents Feature katalog CT şemaları — product / product-category / project / article.
/// Infrastructure host seed’i değil; <see cref="ContentsContentTypeSeedContributor"/> ile kaydedilir.
/// </summary>
public static class ContentsCatalogTypeSeeds
{
    public static ContentTypeSeedDefinition Product() => new()
    {
        Alias = ZestCatalogAliases.Product,
        Name = "Ürün",
        Description =
            "Katalog ürünü — SEO/spec/medya; fiyat gizlenebilir; related/PDF/video şema kancaları.",
        UsesCanvas = false,
        IsSystem = true,
        Fields =
        [
            Field(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, sortOrder: 1),
            Field(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, sortOrder: 2),
            Field(ZestCatalogFieldKeys.CategorySlug, "Kategori", ContentTypeFieldKind.Text, sortOrder: 3),
            Field(ZestCatalogFieldKeys.Sku, "SKU", ContentTypeFieldKind.Text, sortOrder: 4),
            Field(ZestCatalogFieldKeys.Price, "Fiyat", ContentTypeFieldKind.Number, sortOrder: 5),
            Field(ZestCatalogFieldKeys.ShowPrice, "Fiyatı göster", ContentTypeFieldKind.Boolean, sortOrder: 6),
            Field(ZestCatalogFieldKeys.SpecsJson, "Teknik özellikler", ContentTypeFieldKind.Json, sortOrder: 7),
            Field(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, sortOrder: 8),
            Field(ZestCatalogFieldKeys.GalleryJson, "Galeri", ContentTypeFieldKind.Json, sortOrder: 9),
            Field(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, sortOrder: 10),
            Field(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, sortOrder: 11),
            Field(ZestCatalogFieldKeys.OgImage, "Paylaşım görseli", ContentTypeFieldKind.Media, sortOrder: 12),
            Field(ZestCatalogFieldKeys.RelatedProductSlugs, "İlgili ürünler", ContentTypeFieldKind.Json, sortOrder: 13),
            Field(ZestCatalogFieldKeys.PdfUrl, "PDF bağlantısı", ContentTypeFieldKind.Text, sortOrder: 14),
            Field(ZestCatalogFieldKeys.VideoUrl, "Video bağlantısı", ContentTypeFieldKind.Text, sortOrder: 15),
            Field(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, sortOrder: 16)
        ]
    };

    public static ContentTypeSeedDefinition ProductCategory() => new()
    {
        Alias = ZestCatalogAliases.ProductCategory,
        Name = "Ürün kategorisi",
        Description = "Katalog kategori — Büyükbaş/Küçükbaş vb.",
        UsesCanvas = false,
        IsSystem = true,
        Fields =
        [
            Field(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, sortOrder: 1),
            Field(ZestCatalogFieldKeys.Image, "Görsel", ContentTypeFieldKind.Media, sortOrder: 2),
            Field(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, sortOrder: 3),
            Field(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, sortOrder: 4),
            Field(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, sortOrder: 5)
        ]
    };

    public static ContentTypeSeedDefinition Project() => new()
    {
        Alias = ZestCatalogAliases.Project,
        Name = "Proje",
        Description =
            "Referans proje — özet/gövde, kapak, galeri, PDF; project-gallery ile uyumlu.",
        UsesCanvas = false,
        IsSystem = true,
        Fields =
        [
            Field(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, sortOrder: 1),
            Field(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, sortOrder: 2),
            Field(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, sortOrder: 3),
            Field(ZestCatalogFieldKeys.GalleryJson, "Galeri", ContentTypeFieldKind.Json, sortOrder: 4),
            Field(ZestCatalogFieldKeys.PdfUrl, "PDF bağlantısı", ContentTypeFieldKind.Text, sortOrder: 5),
            Field(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, sortOrder: 6),
            Field(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, sortOrder: 7),
            Field(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, sortOrder: 8)
        ]
    };

    public static ContentTypeSeedDefinition Article() => new()
    {
        Alias = ZestCatalogAliases.Article,
        Name = "Makale",
        Description = "İçerik makalesi — özet/gövde, kapak, SEO; Public /yazi; full CPT yok.",
        UsesCanvas = false,
        IsSystem = true,
        Fields =
        [
            Field(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, sortOrder: 1),
            Field(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, required: true, sortOrder: 2),
            Field(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, sortOrder: 3),
            Field(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, sortOrder: 4),
            Field(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, sortOrder: 5),
            Field(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, sortOrder: 6)
        ]
    };

    public static IReadOnlyList<ContentTypeSeedDefinition> All() =>
    [
        Article(),
        Product(),
        ProductCategory(),
        Project()
    ];

    private static ContentTypeFieldInput Field(
        string key,
        string label,
        ContentTypeFieldKind kind,
        bool required = false,
        int sortOrder = 0)
        => new()
        {
            Key = key,
            Label = label,
            FieldKind = kind,
            Required = required,
            SortOrder = sortOrder
        };
}
