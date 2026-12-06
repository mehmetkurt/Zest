namespace codeislife.Zest.Core.Persistence;

/// <summary>
/// Dual-host shared CMS CS/Provider guard (CPH-DB0).
/// Yapılandırma: <c>Zest:SharedCms</c>.
/// </summary>
public sealed class ZestSharedCmsOptions
{
    public const string SectionName = "Zest:SharedCms";

    /// <summary>Varsayılan açık — Admin∥Public aynı fingerprint zorunlu.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Peer fingerprint uyuşmazsa boot’ta fail-fast.
    /// <c>false</c> iken yalnız <c>/health/ready</c> kırmızıya döner.
    /// </summary>
    public bool FailFastOnBoot { get; set; } = true;

    /// <summary>
    /// Bu process’in kimliği (<c>Admin</c> / <c>Public</c>).
    /// Boşsa uygulama adından türetilir.
    /// </summary>
    public string HostId { get; set; } = "";

    /// <summary>DataDir altındaki registry dosya adı.</summary>
    public string FileName { get; set; } = "shared-cms.fingerprint.json";
}
