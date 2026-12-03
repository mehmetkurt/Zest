namespace codeislife.Zest.Core.Localization;

/// <summary>
/// İçerik↔kültür association deposu — slug/entry culture çözümleme iskeleti.
/// EF/persistans zorunlu değil (stub seed); i18n marketplace OUT.
/// </summary>
public interface IZestContentCultureAssociationStore
{
    IReadOnlyList<ZestContentCultureAssociation> All { get; }

    /// <summary>Belirli kültür + tür + slug (culture null → herhangi kültür).</summary>
    ZestContentCultureAssociation? FindBySlug(
        string contentTypeAlias,
        string slug,
        string? cultureName = null);

    IReadOnlyList<ZestContentCultureAssociation> ListByKey(string associationKey);

    IReadOnlyList<ZestContentCultureAssociation> ListByCulture(string cultureName);

    /// <summary>
    /// İstek slug’ı + content culture → depo lookup slug + association satırı + kardeş kültürler.
    /// Bilinmeyen kültür → katalog varsayılan content culture.
    /// </summary>
    ZestContentCultureLookup ResolveLookup(
        string contentTypeAlias,
        string requestSlug,
        string contentCultureName);
}
