namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Dış IdP claim → Zest capability eşlemesi.
/// <see cref="SourceValue"/> <c>*</c> ise aynı tipteki tüm claim değerleri
/// <see cref="Permission"/> olarak (veya passthrough) işlenir.
/// </summary>
public sealed class ZestClaimMappingRule
{
    /// <summary>Kaynak claim tipi (ör. <c>role</c>, <c>groups</c>, <see cref="ZestClaimTypes.Permission"/>).</summary>
    public string SourceClaimType { get; set; } = string.Empty;

    /// <summary>
    /// Kaynak değer. <c>*</c> = tüm değerler.
    /// Passthrough: tip <see cref="ZestClaimTypes.Permission"/> ve Permission <c>*</c> → değer olduğu gibi alınır.
    /// </summary>
    public string SourceValue { get; set; } = string.Empty;

    /// <summary>Hedef <see cref="ZestPermissions"/> string'i veya passthrough için <c>*</c>.</summary>
    public string Permission { get; set; } = string.Empty;
}
