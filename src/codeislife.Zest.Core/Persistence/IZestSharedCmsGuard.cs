namespace codeislife.Zest.Core.Persistence;

/// <summary>Dual-host shared-CS/Provider tutarlılık sonucu.</summary>
public sealed record ZestSharedCmsGuardResult(
    bool Consistent,
    bool Enabled,
    string HostId,
    string Fingerprint,
    IReadOnlyList<string> PeerFingerprints,
    string? Message);

/// <summary>
/// Admin∥Public CMS connection fingerprint kaydı + drift kontrolü (CPH-DB0).
/// CP connection string owner değildir; yalnız shared-CS politikasını enforce eder.
/// </summary>
public interface IZestSharedCmsGuard
{
    /// <summary>Bu host fingerprint’ini DataDir registry’ye yazar.</summary>
    Task PublishAsync(CancellationToken cancellationToken = default);

    /// <summary>Kayıtlı peer’larla karşılaştır; drift ⇒ <see cref="ZestSharedCmsGuardResult.Consistent"/> = false.</summary>
    Task<ZestSharedCmsGuardResult> EvaluateAsync(CancellationToken cancellationToken = default);
}
