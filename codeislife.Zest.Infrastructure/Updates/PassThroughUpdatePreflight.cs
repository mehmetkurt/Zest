using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>MVP preflight — her zaman geçer (gerçek kontroller sonraki faz).</summary>
public sealed class PassThroughUpdatePreflight : IUpdatePreflight
{
    public Task<PreflightResult> RunAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new PreflightResult(true, ["MVP stub: preflight skipped"]));
}
