namespace codeislife.Zest.Core.Updates;

/// <summary>Single-flight update kilidi (MVP: process-local; prod’da distributed).</summary>
public interface IUpdateLock
{
    Task<bool> TryAcquireAsync(string owner, CancellationToken cancellationToken = default);

    Task ReleaseAsync(string owner, CancellationToken cancellationToken = default);

    Task<bool> IsHeldAsync(CancellationToken cancellationToken = default);

    Task<string?> GetOwnerAsync(CancellationToken cancellationToken = default);
}
