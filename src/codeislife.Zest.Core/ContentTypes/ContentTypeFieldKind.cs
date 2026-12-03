namespace codeislife.Zest.Core.ContentTypes;

/// <summary>ContentType katalog alan türü (iskelet; full CPT değil).</summary>
public enum ContentTypeFieldKind
{
    Text = 0,
    RichText = 1,
    Number = 2,
    Boolean = 3,
    Media = 4,
    /// <summary>JSON metin — specs / gallery / related-product-slugs şema kancaları.</summary>
    Json = 5
}
