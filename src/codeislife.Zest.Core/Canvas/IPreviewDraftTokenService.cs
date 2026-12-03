namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// PreviewHub için imzalı kısa ömürlü draft token üretimi ve doğrulama.
/// Kararlı pageId hash kullanılmaz; süresi dolmuş / geçersiz token reddedilir.
/// </summary>
public interface IPreviewDraftTokenService
{
    /// <summary>Sayfa için yeni imzalı token üretir (Save ≠ Publish).</summary>
    string Issue(string pageId, DateTimeOffset? utcNow = null);

    /// <summary>
    /// İmzayı ve süreyi doğrular. Geçersiz / süresi dolmuş token için <c>false</c>.
    /// </summary>
    bool TryValidate(string token, out PreviewTokenPayload? payload, DateTimeOffset? utcNow = null);

    /// <summary>
    /// Token geçerliyse ve <paramref name="expectedPageId"/> ile eşleşiyorsa payload döner;
    /// aksi halde <c>null</c>.
    /// </summary>
    PreviewTokenPayload? ValidateForPage(string token, string expectedPageId, DateTimeOffset? utcNow = null);
}
