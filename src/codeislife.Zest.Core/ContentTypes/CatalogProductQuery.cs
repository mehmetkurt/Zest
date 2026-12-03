namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// Public katalog discovery — metin arama, kategori filtresi, sıralama (SSR / Content API ortak).
/// JS-only gövde yok; küçük kataloglarda bellek içi uygula.
/// </summary>
public static class CatalogProductQuery
{
    public const string SortName = "ad";
    public const string SortOrder = "sort-order";
    public const string SortDate = "tarih";

    /// <summary>Varsayılan: <see cref="SortDate"/> (UpdatedAtUtc DESC → Title).</summary>
    public static string NormalizeSort(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
            return SortDate;

        var key = sort.Trim().ToLowerInvariant();
        return key switch
        {
            "ad" or "name" or "title" => SortName,
            "sort-order" or "sira" or "sıra" or "order" => SortOrder,
            "tarih" or "date" or "updated" => SortDate,
            _ => SortDate
        };
    }

    /// <summary>
    /// Ürün listesine kategori + metin arama + sıralama uygular.
    /// Arama: başlık, özet, SKU (OrdinalIgnoreCase contains).
    /// </summary>
    public static IReadOnlyList<CatalogEntryDocument> Apply(
        IEnumerable<CatalogEntryDocument> products,
        string? categorySlug = null,
        string? search = null,
        string? sort = null)
    {
        ArgumentNullException.ThrowIfNull(products);

        IEnumerable<CatalogEntryDocument> query = products;

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            var cat = categorySlug.Trim();
            query = query.Where(p =>
                string.Equals(Get(p, ZestCatalogFieldKeys.CategorySlug), cat, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(p => MatchesSearch(p, q));
        }

        var sortKey = NormalizeSort(sort);
        query = sortKey switch
        {
            SortName => query
                .OrderBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
                .ThenBy(p => p.Slug, StringComparer.OrdinalIgnoreCase),
            SortOrder => query
                .OrderBy(ParseSortOrder)
                .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase),
            _ => query
                .OrderByDescending(p => p.UpdatedAtUtc)
                .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
        };

        return query.ToList();
    }

    /// <summary>
    /// Liste URL sorgu dizisi — boş değerleri atlar; varsayılan <c>sirala=tarih</c> URL’de yok.
    /// </summary>
    public static string BuildQueryString(
        string? categorySlug = null,
        string? search = null,
        string? sort = null)
    {
        var parts = new List<string>(3);
        if (!string.IsNullOrWhiteSpace(categorySlug))
            parts.Add("kategori=" + Uri.EscapeDataString(categorySlug.Trim()));
        if (!string.IsNullOrWhiteSpace(search))
            parts.Add("q=" + Uri.EscapeDataString(search.Trim()));

        var normalized = NormalizeSort(sort);
        if (normalized != SortDate)
            parts.Add("sirala=" + Uri.EscapeDataString(normalized));

        return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
    }

    /// <summary><c>/urunler</c> + sorgu; SEO canonical için yalnızca kategori.</summary>
    public static string BuildListPath(
        string? categorySlug = null,
        string? search = null,
        string? sort = null,
        bool forCanonical = false)
    {
        if (forCanonical)
        {
            return string.IsNullOrWhiteSpace(categorySlug)
                ? "/urunler"
                : "/urunler?kategori=" + Uri.EscapeDataString(categorySlug.Trim());
        }

        return "/urunler" + BuildQueryString(categorySlug, search, sort);
    }

    private static bool MatchesSearch(CatalogEntryDocument product, string q)
    {
        if (product.Title.Contains(q, StringComparison.OrdinalIgnoreCase))
            return true;
        if (product.Slug.Contains(q, StringComparison.OrdinalIgnoreCase))
            return true;

        var summary = Get(product, ZestCatalogFieldKeys.Summary);
        if (!string.IsNullOrEmpty(summary) && summary.Contains(q, StringComparison.OrdinalIgnoreCase))
            return true;

        var sku = Get(product, ZestCatalogFieldKeys.Sku);
        return !string.IsNullOrEmpty(sku) && sku.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private static int ParseSortOrder(CatalogEntryDocument entry)
    {
        var raw = Get(entry, ZestCatalogFieldKeys.SortOrder);
        return int.TryParse(raw, out var n) ? n : int.MaxValue;
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;
}
