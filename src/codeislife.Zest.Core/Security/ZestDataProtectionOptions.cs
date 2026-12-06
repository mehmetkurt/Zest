namespace codeislife.Zest.Core.Security;

/// <summary>
/// Shared Data Protection (CPH-K1). Yapılandırma: <c>Zest:DataProtection</c>.
/// </summary>
public sealed class ZestDataProtectionOptions
{
    public const string SectionName = "Zest:DataProtection";

    /// <summary>Tüm host/slot’larda aynı uygulama adı (cookie/antiforgery paylaşımı).</summary>
    public string ApplicationName { get; set; } = "Zest";

    /// <summary>
    /// Paylaşılan key ring dizini. Boşsa varsayılan ASP.NET key store.
    /// Göreli yollar ContentRoot’a çözülür; dual-host’ta mutlak/shared volume önerilir.
    /// </summary>
    public string? KeyPath { get; set; }

    /// <summary><c>true</c> iken AddZestDataProtection key ring’i yapılandırır.</summary>
    public bool Enabled { get; set; } = true;
}
