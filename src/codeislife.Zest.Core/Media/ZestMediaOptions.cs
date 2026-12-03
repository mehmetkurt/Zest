namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya operatör ayarları (<c>Zest:Media</c>).
/// <see cref="RequireAlt"/> kapalıyken soft <c>altMissing</c> uyarısı kalır; açıkken görsel upload hard reject.
/// </summary>
public sealed class ZestMediaOptions
{
    public const string SectionName = "Zest:Media";

    /// <summary>
    /// Görsel yüklemede alt metin zorunlu mu?
    /// Varsayılan <c>false</c> — soft uyarı; mevcut varlıklar soft kalır.
    /// </summary>
    public bool RequireAlt { get; set; }
}
