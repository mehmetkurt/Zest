using codeislife.Zest.Core.Localization;

namespace codeislife.Zest.Infrastructure.Localization;

/// <summary>
/// TR+EN association seed — ayrı EN sayfa/kayıt yokken EN slug → TR lookup.
/// </summary>
public sealed class StubZestContentCultureAssociationStore : IZestContentCultureAssociationStore
{
    private readonly IZestCultureCatalog _cultures;
    private readonly IReadOnlyList<ZestContentCultureAssociation> _all;

    public StubZestContentCultureAssociationStore(IZestCultureCatalog cultures)
    {
        _cultures = cultures ?? throw new ArgumentNullException(nameof(cultures));
        _all =
        [
            new ZestContentCultureAssociation("page:home", ZestContentCultureKinds.Page, "tr-TR", "home"),
            new ZestContentCultureAssociation("page:home", ZestContentCultureKinds.Page, "en-US", "home"),

            // EN public slug "privacy" → henüz ayrı EN sayfa yok; lookup TR "kvkk"
            new ZestContentCultureAssociation("page:kvkk", ZestContentCultureKinds.Page, "tr-TR", "kvkk"),
            new ZestContentCultureAssociation(
                "page:kvkk", ZestContentCultureKinds.Page, "en-US", "privacy", lookupSlug: "kvkk"),

            new ZestContentCultureAssociation(
                "product:demo-press", ZestContentCultureKinds.Product, "tr-TR", "hidrolik-pres"),
            new ZestContentCultureAssociation(
                "product:demo-press",
                ZestContentCultureKinds.Product,
                "en-US",
                "hydraulic-press",
                lookupSlug: "hidrolik-pres"),
        ];
    }

    public IReadOnlyList<ZestContentCultureAssociation> All => _all;

    public ZestContentCultureAssociation? FindBySlug(
        string contentTypeAlias,
        string slug,
        string? cultureName = null)
    {
        if (string.IsNullOrWhiteSpace(contentTypeAlias) || string.IsNullOrWhiteSpace(slug))
            return null;

        var type = contentTypeAlias.Trim().ToLowerInvariant();
        var normalizedSlug = ZestContentCultureAssociation.NormalizeSlug(slug);
        var culture = string.IsNullOrWhiteSpace(cultureName)
            ? null
            : ZestCultureInfo.Normalize(cultureName);

        return _all.FirstOrDefault(a =>
            string.Equals(a.ContentTypeAlias, type, StringComparison.Ordinal)
            && string.Equals(a.Slug, normalizedSlug, StringComparison.Ordinal)
            && (culture is null
                || string.Equals(a.CultureName, culture, StringComparison.OrdinalIgnoreCase)));
    }

    public IReadOnlyList<ZestContentCultureAssociation> ListByKey(string associationKey)
    {
        if (string.IsNullOrWhiteSpace(associationKey))
            return [];

        var key = associationKey.Trim();
        return _all
            .Where(a => string.Equals(a.AssociationKey, key, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.CultureName, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public IReadOnlyList<ZestContentCultureAssociation> ListByCulture(string cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName))
            return [];

        var culture = ZestCultureInfo.Normalize(cultureName);
        return _all
            .Where(a => string.Equals(a.CultureName, culture, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.AssociationKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(a => a.Slug, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public ZestContentCultureLookup ResolveLookup(
        string contentTypeAlias,
        string requestSlug,
        string contentCultureName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestSlug);

        var type = contentTypeAlias.Trim().ToLowerInvariant();
        var slug = ZestContentCultureAssociation.NormalizeSlug(requestSlug);
        var culture = ResolveContentCultureName(contentCultureName);

        var exact = FindBySlug(type, slug, culture);
        if (exact is not null)
        {
            return new ZestContentCultureLookup(
                RequestSlug: slug,
                LookupSlug: exact.LookupSlug,
                ContentCultureName: culture,
                AssociationKey: exact.AssociationKey,
                Match: exact,
                Alternates: ListByKey(exact.AssociationKey));
        }

        // Slug başka kültürde tanımlıysa → istenen kültürün satırına geç (yoksa o satırın LookupSlug’ı)
        var any = FindBySlug(type, slug, cultureName: null);
        if (any is not null)
        {
            var siblings = ListByKey(any.AssociationKey);
            var preferred = siblings.FirstOrDefault(a =>
                string.Equals(a.CultureName, culture, StringComparison.OrdinalIgnoreCase));
            var match = preferred ?? any;
            return new ZestContentCultureLookup(
                RequestSlug: slug,
                LookupSlug: match.LookupSlug,
                ContentCultureName: culture,
                AssociationKey: any.AssociationKey,
                Match: match,
                Alternates: siblings);
        }

        return new ZestContentCultureLookup(
            RequestSlug: slug,
            LookupSlug: slug,
            ContentCultureName: culture,
            AssociationKey: null,
            Match: null,
            Alternates: []);
    }

    private string ResolveContentCultureName(string? contentCultureName)
    {
        var found = _cultures.Find(contentCultureName);
        if (found is not null && found.IsContentCulture)
            return found.Name;

        var fallback = _cultures.Cultures.FirstOrDefault(c => c.IsContentCulture)
                       ?? _cultures.DefaultCulture;
        return fallback.Name;
    }
}
