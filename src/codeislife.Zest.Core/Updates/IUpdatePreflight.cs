namespace codeislife.Zest.Core.Updates;

public sealed record PreflightResult(bool Passed, IReadOnlyList<string> Messages);

/// <summary>Update öncesi uyumluluk / bağımlılık / validator kontrolü.</summary>
public interface IUpdatePreflight
{
    Task<PreflightResult> RunAsync(CancellationToken cancellationToken = default);
}
