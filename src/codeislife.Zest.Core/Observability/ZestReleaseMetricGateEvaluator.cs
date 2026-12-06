using Microsoft.Extensions.Options;

namespace codeislife.Zest.Core.Observability;

/// <inheritdoc cref="IZestReleaseMetricGate" />
public sealed class ZestReleaseMetricGateEvaluator(
    IOptions<ZestReleaseMetricGateOptions>? options = null) : IZestReleaseMetricGate
{
    public ZestReleaseMetricGateResult Evaluate(ZestReleaseMetricSample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        var opts = options?.Value ?? new ZestReleaseMetricGateOptions();
        var messages = new List<string>
        {
            $"Metric gate release={sample.ReleaseId} slot={sample.Slot} n={sample.SampleCount} window≈{opts.WindowSeconds}s"
        };

        if (sample.SampleCount <= 0)
        {
            messages.Add("Örneklem yok — gate FAIL (düşük trafikte erken başarı sayma).");
            return new ZestReleaseMetricGateResult(false, messages);
        }

        var passed = true;

        if (sample.ReadyErrorRate > opts.MaxReadyErrorRate)
        {
            passed = false;
            messages.Add(
                $"Ready error rate {sample.ReadyErrorRate:P2} > eşik {opts.MaxReadyErrorRate:P2} — cutover geri al.");
        }
        else
        {
            messages.Add($"Ready error rate OK ({sample.ReadyErrorRate:P2}).");
        }

        if (sample.BaselineApplicationErrorRate is { } baselineErr && baselineErr > 0)
        {
            var mult = sample.ApplicationErrorRate / baselineErr;
            if (mult > opts.MaxErrorRateMultiplierVsBaseline)
            {
                passed = false;
                messages.Add(
                    $"App 5xx ×{mult:F2} baseline vs eşik ×{opts.MaxErrorRateMultiplierVsBaseline:F2}.");
            }
            else
            {
                messages.Add($"App 5xx vs baseline OK (×{mult:F2}).");
            }
        }
        else
        {
            messages.Add("Baseline app error yok — çarpan kontrolü atlandı.");
        }

        if (sample.BaselineP95LatencyMs is { } baselineP95 && baselineP95 > 0)
        {
            var latMult = sample.P95LatencyMs / baselineP95;
            if (latMult > opts.MaxP95LatencyMultiplierVsBaseline)
            {
                passed = false;
                messages.Add(
                    $"P95 latency ×{latMult:F2} vs eşik ×{opts.MaxP95LatencyMultiplierVsBaseline:F2}.");
            }
            else
            {
                messages.Add($"P95 latency vs baseline OK (×{latMult:F2}).");
            }
        }
        else
        {
            messages.Add("Baseline P95 yok — latency çarpanı atlandı.");
        }

        messages.Add(passed ? "Metric gate geçti." : "Metric gate başarısız — rollback runbook.");
        return new ZestReleaseMetricGateResult(passed, messages);
    }
}
