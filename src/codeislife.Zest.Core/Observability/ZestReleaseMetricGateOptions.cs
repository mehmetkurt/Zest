namespace codeislife.Zest.Core.Observability;

/// <summary>
/// Release metric gate eşikleri (ZD-OTel / ZD §10). Yapılandırma: <c>Zest:Observability:MetricGate</c>.
/// CI takip prefs kapalı — evaluator iskelet; otomatik pipeline bağlanmaz.
/// </summary>
public sealed class ZestReleaseMetricGateOptions
{
    public const string SectionName = "Zest:Observability:MetricGate";

    /// <summary>Yeni slot ready 5xx oranı üst sınırı (0–1). Örn. 0.01 = %1.</summary>
    public double MaxReadyErrorRate { get; set; } = 0.01;

    /// <summary>Uygulama 5xx’inin baseline’a oranı (ör. 2 = ×2).</summary>
    public double MaxErrorRateMultiplierVsBaseline { get; set; } = 2.0;

    /// <summary>P95 latency artış oranı vs baseline (ör. 1.2 = +%20).</summary>
    public double MaxP95LatencyMultiplierVsBaseline { get; set; } = 1.2;

    /// <summary>Değerlendirme penceresi (saniye) — runbook referansı.</summary>
    public int WindowSeconds { get; set; } = 120;
}
