using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>Basit preflight — Feature/tema DI yokken testler için.</summary>
public sealed class PassThroughUpdatePreflight : IUpdatePreflight
{
    public Task<PreflightResult> RunAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new PreflightResult(true, ["Pass-through preflight OK"]));
}
