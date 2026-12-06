using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Core.Studio;

/// <summary>
/// A5 — Relation hedef çözümü (sayfa vs katalog alias). CPT/model builder OUT.
/// </summary>
public static class StudioRelationLookup
{
    public const string TargetPage = "page";
    public const string TargetCatalog = "catalog";

    /// <summary>Relation string → sayfa hedefi mi?</summary>
    public static bool IsPageTarget(string? relation)
    {
        var t = Normalize(relation);
        return t is TargetPage or "pages" or "dynamic-page";
    }

    /// <summary>
    /// Relation → katalog CT alias. <c>page</c> için null.
    /// Bilinmeyen değer alias olarak geçer (örn. product-category).
    /// <c>catalog</c> → null type filtresi (tüm katalog).
    /// </summary>
    public static string? CatalogTypeFilter(string? relation)
    {
        if (IsPageTarget(relation))
            return null;

        var t = Normalize(relation);
        if (t.Length == 0 || t is TargetCatalog or "any")
            return null;

        return t switch
        {
            "product" => ZestCatalogAliases.Product,
            "products" => ZestCatalogAliases.Product,
            "category" => ZestCatalogAliases.ProductCategory,
            "categories" => ZestCatalogAliases.ProductCategory,
            "product-category" => ZestCatalogAliases.ProductCategory,
            "project" => ZestCatalogAliases.Project,
            "projects" => ZestCatalogAliases.Project,
            "article" => ZestCatalogAliases.Article,
            "articles" => ZestCatalogAliases.Article,
            _ => t
        };
    }

    /// <summary>Related kind için bilinen alan yolu önerileri (kolon üretmez).</summary>
    public static IReadOnlyList<string> RelatedPathSuggestions(string? relation)
    {
        if (IsPageTarget(relation))
        {
            return
            [
                "page.title",
                "page.slug",
                "page.status"
            ];
        }

        var alias = CatalogTypeFilter(relation) ?? ZestCatalogAliases.Product;
        return alias switch
        {
            ZestCatalogAliases.Product =>
            [
                "product.title",
                "product.slug",
                $"product.{ZestCatalogFieldKeys.Summary}",
                $"product.{ZestCatalogFieldKeys.Sku}",
                $"product.{ZestCatalogFieldKeys.Price}",
                $"product.{ZestCatalogFieldKeys.CategorySlug}",
                $"product.{ZestCatalogFieldKeys.Image}"
            ],
            ZestCatalogAliases.ProductCategory =>
            [
                "product-category.title",
                "product-category.slug",
                $"product-category.{ZestCatalogFieldKeys.Summary}",
                $"product-category.{ZestCatalogFieldKeys.Image}"
            ],
            ZestCatalogAliases.Project =>
            [
                "project.title",
                "project.slug",
                $"project.{ZestCatalogFieldKeys.Summary}",
                $"project.{ZestCatalogFieldKeys.Image}"
            ],
            ZestCatalogAliases.Article =>
            [
                "article.title",
                "article.slug",
                $"article.{ZestCatalogFieldKeys.Summary}",
                $"article.{ZestCatalogFieldKeys.Body}"
            ],
            _ =>
            [
                $"{alias}.title",
                $"{alias}.slug"
            ]
        };
    }

    private static string Normalize(string? relation) =>
        (relation ?? string.Empty).Trim().ToLowerInvariant();
}
