namespace codeislife.Zest.Core.Localization;

/// <summary>
/// İçerik↔kültür association satırı — aynı mantıksal içeriğin kültür varyantı (slug + lookup).
/// UI kültür ≠ content kültür; marketplace / field-partition OUT.
/// </summary>
public sealed class ZestContentCultureAssociation
{
    public ZestContentCultureAssociation(
        string associationKey,
        string contentTypeAlias,
        string cultureName,
        string slug,
        string? lookupSlug = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(associationKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureName);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        AssociationKey = associationKey.Trim();
        ContentTypeAlias = contentTypeAlias.Trim().ToLowerInvariant();
        CultureName = ZestCultureInfo.Normalize(cultureName);
        Slug = NormalizeSlug(slug);
        LookupSlug = NormalizeSlug(string.IsNullOrWhiteSpace(lookupSlug) ? slug : lookupSlug);
    }

    /// <summary>Paylaşılan mantıksal anahtar (ör. <c>page:kvkk</c>).</summary>
    public string AssociationKey { get; }

    /// <summary>İçerik türü alias (<c>page</c>, <c>product</c>, …).</summary>
    public string ContentTypeAlias { get; }

    public string CultureName { get; }

    /// <summary>Bu kültürdeki public / API slug (route veya query ile gelen).</summary>
    public string Slug { get; }

    /// <summary>
    /// Depo (DB) lookup slug’ı — kültür satırı henüz ayrı kayıt değilse varsayılan kültür slug’ına düşer.
    /// </summary>
    public string LookupSlug { get; }

    public static string NormalizeSlug(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim().ToLowerInvariant();
    }
}

/// <summary>Association lookup sonucu — Public/Content API çözümleme.</summary>
public sealed record ZestContentCultureLookup(
    string RequestSlug,
    string LookupSlug,
    string ContentCultureName,
    string? AssociationKey,
    ZestContentCultureAssociation? Match,
    IReadOnlyList<ZestContentCultureAssociation> Alternates);
