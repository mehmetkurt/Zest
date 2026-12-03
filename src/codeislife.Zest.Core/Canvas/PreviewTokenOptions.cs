namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// İmzalı kısa ömürlü preview token ayarları.
/// Yapılandırma: <c>Zest:PreviewToken</c> (SigningKey + LifetimeMinutes).
/// Prod’da varsayılan <see cref="DevelopmentSigningKey"/> kullanılmamalı.
/// </summary>
public sealed class PreviewTokenOptions
{
    public const string SectionName = "Zest:PreviewToken";

    /// <summary>Geliştirme varsayılanı — prod’da değiştirilmeli.</summary>
    public const string DevelopmentSigningKey = "zest-dev-preview-signing-key-change-me";

    /// <summary>HMAC imza anahtarı. Boş bırakılırsa geliştirme varsayılanı kullanılır.</summary>
    public string SigningKey { get; set; } = DevelopmentSigningKey;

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

    /// <summary>Prod riski: boş veya geliştirme anahtarı.</summary>
    public bool IsUsingDevelopmentSigningKey
    {
        get
        {
            var key = string.IsNullOrWhiteSpace(SigningKey)
                ? DevelopmentSigningKey
                : SigningKey.Trim();
            return string.Equals(key, DevelopmentSigningKey, StringComparison.Ordinal);
        }
    }
}
