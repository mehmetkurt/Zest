namespace codeislife.Zest.Core.Observability;

/// <summary>Cutover sonrası ölçülen metrik örneği (OTel/collector’dan beslenir — iskelet).</summary>
public sealed record ZestReleaseMetricSample(
    string ReleaseId,
    string Slot,
    double ReadyErrorRate,
    double ApplicationErrorRate,
    double? BaselineApplicationErrorRate,
    double P95LatencyMs,
    double? BaselineP95LatencyMs,
    int SampleCount);

/// <summary>Metric gate değerlendirme sonucu.</summary>
public sealed record ZestReleaseMetricGateResult(
    bool Passed,
    IReadOnlyList<string> Messages);

/// <summary>
/// ZD §10 release metric gate iskeleti.
/// Gerçek OTel collector / CI takip OUT (prefs); operatör veya harici job sample besler.
/// </summary>
public interface IZestReleaseMetricGate
{
    ZestReleaseMetricGateResult Evaluate(ZestReleaseMetricSample sample);
}
