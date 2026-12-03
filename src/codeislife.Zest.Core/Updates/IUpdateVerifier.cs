namespace codeislife.Zest.Core.Updates;

public sealed record VerifyResult(bool Passed, IReadOnlyList<string> Messages);

/// <summary>Migrate sonrası integrity / smoke doğrulama.</summary>
public interface IUpdateVerifier
{
    Task<VerifyResult> VerifyAsync(CancellationToken cancellationToken = default);
}
