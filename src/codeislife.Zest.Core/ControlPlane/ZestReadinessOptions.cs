namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Readiness sertleştirme (CPH-R1). Yapılandırma: <c>Zest:Readiness</c>.
/// </summary>
public sealed class ZestReadinessOptions
{
    public const string SectionName = "Zest:Readiness";

    /// <summary>CMS DB ping zorunlu (varsayılan true).</summary>
    public bool RequireDbPing { get; set; } = true;

    /// <summary>DB ping zaman aşımı (ms).</summary>
    public int DbPingTimeoutMs { get; set; } = 2000;

    /// <summary>
    /// Beklenen schema pin (ledger Id veya Version). Boşsa atlanır.
    /// Release manifest <c>requiredSchemaVersion</c> ile aynı semantik.
    /// </summary>
    public string? RequiredSchemaVersion { get; set; }

    /// <summary>Opsiyonel release manifest yolu — <c>requiredSchemaVersion</c> okunur (pin yoksa).</summary>
    public string? ReleaseManifestPath { get; set; }

    /// <summary>Warm-up URL’lere HTTP GET (varsayılan true).</summary>
    public bool WarmupHttpGet { get; set; } = true;

    /// <summary>Warm-up GET zaman aşımı (ms) — URL başına.</summary>
    public int WarmupTimeoutMs { get; set; } = 1500;

    /// <summary>Warm-up’ta en fazla kaç URL denenecek.</summary>
    public int WarmupMaxUrls { get; set; } = 8;

    /// <summary>
    /// Warm-up relative URL’ler için taban (örn. <c>http://127.0.0.1:5122</c>).
    /// Boşsa warm-up GET yalnız absolute URL’lerde çalışır.
    /// </summary>
    public string? WarmupBaseUrl { get; set; }

    /// <summary>Warm-up GET başarısız olursa ready=false.</summary>
    public bool WarmupFailureFailsReady { get; set; } = false;
}
