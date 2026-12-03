using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Domain.ContentTypes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>product / product-category / project sistem tip şemaları (M2 + M7 kancaları).</summary>
public static class ZestCatalogTypeSeeds
{
    public static ContentTypeDefinition Product() => ContentTypeDefinition.Create(
        alias: ZestCatalogAliases.Product,
        name: "Ürün",
        description: "Katalog ürünü — SEO/spec/medya; fiyat gizlenebilir; related/PDF/video şema kancaları.",
        usesCanvas: false,
        isSystem: true,
        fields:
        [
            ContentTypeField.Create(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, required: false, sortOrder: 1),
            ContentTypeField.Create(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, required: false, sortOrder: 2),
            ContentTypeField.Create(ZestCatalogFieldKeys.CategorySlug, "Kategori slug", ContentTypeFieldKind.Text, required: false, sortOrder: 3),
            ContentTypeField.Create(ZestCatalogFieldKeys.Sku, "SKU", ContentTypeFieldKind.Text, required: false, sortOrder: 4),
            ContentTypeField.Create(ZestCatalogFieldKeys.Price, "Fiyat", ContentTypeFieldKind.Number, required: false, sortOrder: 5),
            ContentTypeField.Create(ZestCatalogFieldKeys.ShowPrice, "Fiyatı göster", ContentTypeFieldKind.Boolean, required: false, sortOrder: 6),
            ContentTypeField.Create(ZestCatalogFieldKeys.SpecsJson, "Teknik özellikler (JSON)", ContentTypeFieldKind.Json, required: false, sortOrder: 7),
            ContentTypeField.Create(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, required: false, sortOrder: 8),
            ContentTypeField.Create(ZestCatalogFieldKeys.GalleryJson, "Galeri (JSON)", ContentTypeFieldKind.Json, required: false, sortOrder: 9),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, required: false, sortOrder: 10),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, required: false, sortOrder: 11),
            ContentTypeField.Create(ZestCatalogFieldKeys.OgImage, "OG görsel", ContentTypeFieldKind.Media, required: false, sortOrder: 12),
            ContentTypeField.Create(ZestCatalogFieldKeys.RelatedProductSlugs, "İlgili ürün slug’ları (JSON)", ContentTypeFieldKind.Json, required: false, sortOrder: 13),
            ContentTypeField.Create(ZestCatalogFieldKeys.PdfUrl, "PDF URL", ContentTypeFieldKind.Text, required: false, sortOrder: 14),
            ContentTypeField.Create(ZestCatalogFieldKeys.VideoUrl, "Video URL", ContentTypeFieldKind.Text, required: false, sortOrder: 15),
            ContentTypeField.Create(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, required: false, sortOrder: 16)
        ]);

    public static ContentTypeDefinition ProductCategory() => ContentTypeDefinition.Create(
        alias: ZestCatalogAliases.ProductCategory,
        name: "Ürün kategorisi",
        description: "Katalog kategori — Büyükbaş/Küçükbaş vb.",
        usesCanvas: false,
        isSystem: true,
        fields:
        [
            ContentTypeField.Create(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, required: false, sortOrder: 1),
            ContentTypeField.Create(ZestCatalogFieldKeys.Image, "Görsel", ContentTypeFieldKind.Media, required: false, sortOrder: 2),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, required: false, sortOrder: 3),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, required: false, sortOrder: 4),
            ContentTypeField.Create(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, required: false, sortOrder: 5)
        ]);

    public static ContentTypeDefinition Project() => ContentTypeDefinition.Create(
        alias: ZestCatalogAliases.Project,
        name: "Proje",
        description: "Referans proje — özet/gövde, kapak, galeri JSON, PDF; project-gallery ile uyumlu.",
        usesCanvas: false,
        isSystem: true,
        fields:
        [
            ContentTypeField.Create(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, required: false, sortOrder: 1),
            ContentTypeField.Create(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, required: false, sortOrder: 2),
            ContentTypeField.Create(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, required: false, sortOrder: 3),
            ContentTypeField.Create(ZestCatalogFieldKeys.GalleryJson, "Galeri (JSON)", ContentTypeFieldKind.Json, required: false, sortOrder: 4),
            ContentTypeField.Create(ZestCatalogFieldKeys.PdfUrl, "PDF URL", ContentTypeFieldKind.Text, required: false, sortOrder: 5),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, required: false, sortOrder: 6),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, required: false, sortOrder: 7),
            ContentTypeField.Create(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, required: false, sortOrder: 8)
        ]);

    public static ContentTypeDefinition Article() => ContentTypeDefinition.Create(
        alias: ZestCatalogAliases.Article,
        name: "Makale",
        description: "İçerik makalesi — özet/gövde, kapak, SEO; Public /yazi; full CPT yok.",
        usesCanvas: false,
        isSystem: true,
        fields:
        [
            ContentTypeField.Create(ZestCatalogFieldKeys.Summary, "Özet", ContentTypeFieldKind.Text, required: false, sortOrder: 1),
            ContentTypeField.Create(ZestCatalogFieldKeys.Body, "Gövde", ContentTypeFieldKind.RichText, required: true, sortOrder: 2),
            ContentTypeField.Create(ZestCatalogFieldKeys.Image, "Kapak görseli", ContentTypeFieldKind.Media, required: false, sortOrder: 3),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoTitle, "SEO başlık", ContentTypeFieldKind.Text, required: false, sortOrder: 4),
            ContentTypeField.Create(ZestCatalogFieldKeys.SeoDescription, "SEO açıklama", ContentTypeFieldKind.Text, required: false, sortOrder: 5),
            ContentTypeField.Create(ZestCatalogFieldKeys.SortOrder, "Sıra", ContentTypeFieldKind.Number, required: false, sortOrder: 6)
        ]);
}
