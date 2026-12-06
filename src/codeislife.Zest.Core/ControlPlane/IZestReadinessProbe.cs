namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Process readiness — Blue-Green warm-up / traffic gate.</summary>
public sealed record ZestReadinessResult(
    bool Ready,
    IReadOnlyList<string> Messages,
    IReadOnlyList<string> WarmupUrls);

/// <summary>
/// Readiness kancası — Control Plane + asset warm-up.
/// Liveness ≠ readiness; hot-swap OUT.
/// </summary>
public interface IZestReadinessProbe
{
    Task<ZestReadinessResult> CheckAsync(CancellationToken cancellationToken = default);
}
