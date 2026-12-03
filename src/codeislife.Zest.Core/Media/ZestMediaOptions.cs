namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya operatör ayarları (<c>Zest:Media</c>).
/// <see cref="RequireAlt"/> kapalıyken soft <c>altMissing</c> uyarısı kalır; açıkken görsel upload hard reject.
/// <see cref="BlockPublishOnMissingAlt"/> publish-time envanter hard gate (varsayılan soft uyarı).
/// </summary>
public sealed class ZestMediaOptions
{
    public const string SectionName = "Zest:Media";

    /// <summary>
    /// Görsel yüklemede alt metin zorunlu mu?
    /// Varsayılan <c>false</c> — soft uyarı; mevcut varlıklar soft kalır.
    /// </summary>
    public bool RequireAlt { get; set; }

    /// <summary>
    /// Alt-eksik görsel envanteri varken sayfa/katalog yayınını engelle.
    /// Varsayılan <c>false</c> — soft TempData uyarısı + envanter linki; PDF/video etkilenmez.
    /// </summary>
    public bool BlockPublishOnMissingAlt { get; set; }
}
