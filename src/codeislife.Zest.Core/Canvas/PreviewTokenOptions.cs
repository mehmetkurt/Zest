namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// İmzalı kısa ömürlü preview token ayarları.
/// Yapılandırma: <c>Zest:PreviewToken</c> (SigningKey + LifetimeMinutes).
/// </summary>
public sealed class PreviewTokenOptions
{
    public const string SectionName = "Zest:PreviewToken";

    /// <summary>HMAC imza anahtarı. Boş bırakılırsa geliştirme varsayılanı kullanılır.</summary>
    public string SigningKey { get; set; } = "zest-dev-preview-signing-key-change-me";

    /// <summary>Token yaşam süresi (dakika). Minimum 1.</summary>
    public int LifetimeMinutes { get; set; } = 30;

    public TimeSpan Lifetime
    {
        get
        {
            var minutes = LifetimeMinutes < 1 ? 1 : LifetimeMinutes;
            return TimeSpan.FromMinutes(minutes);
        }
    }
}
