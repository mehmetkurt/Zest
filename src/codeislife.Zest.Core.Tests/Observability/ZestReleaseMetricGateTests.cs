using codeislife.Zest.Core.Observability;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Observability;

public sealed class ZestReleaseMetricGateTests
{
    [Fact]
    public void Gate_passes_within_thresholds()
    {
        var gate = new ZestReleaseMetricGateEvaluator(Options.Create(new ZestReleaseMetricGateOptions()));
        var result = gate.Evaluate(new ZestReleaseMetricSample(
            ReleaseId: "1.5.0",
            Slot: "green",
            ReadyErrorRate: 0.0,
            ApplicationErrorRate: 0.01,
            BaselineApplicationErrorRate: 0.008,
            P95LatencyMs: 110,
            BaselineP95LatencyMs: 100,
            SampleCount: 500));

        Assert.True(result.Passed, string.Join("; ", result.Messages));
    }

    [Fact]
    public void Gate_fails_on_ready_errors_and_empty_sample()
    {
        var gate = new ZestReleaseMetricGateEvaluator(Options.Create(new ZestReleaseMetricGateOptions
        {
            MaxReadyErrorRate = 0.01
        }));

        var empty = gate.Evaluate(new ZestReleaseMetricSample(
            "x", "green", 0, 0, null, 0, null, SampleCount: 0));
        Assert.False(empty.Passed);

        var readyFail = gate.Evaluate(new ZestReleaseMetricSample(
            "x", "green",
            ReadyErrorRate: 0.05,
            ApplicationErrorRate: 0,
            BaselineApplicationErrorRate: null,
            P95LatencyMs: 50,
            BaselineP95LatencyMs: null,
            SampleCount: 100));
        Assert.False(readyFail.Passed);
        Assert.Contains(readyFail.Messages, m => m.Contains("Ready error", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Gate_fails_when_latency_blows_baseline()
    {
        var gate = new ZestReleaseMetricGateEvaluator(Options.Create(new ZestReleaseMetricGateOptions
        {
            MaxP95LatencyMultiplierVsBaseline = 1.2
        }));
        var result = gate.Evaluate(new ZestReleaseMetricSample(
            "1.5.0", "green",
            ReadyErrorRate: 0,
            ApplicationErrorRate: 0.01,
            BaselineApplicationErrorRate: 0.01,
            P95LatencyMs: 200,
            BaselineP95LatencyMs: 100,
            SampleCount: 200));

        Assert.False(result.Passed);
        Assert.Contains(result.Messages, m => m.Contains("P95", StringComparison.Ordinal));
    }
}
