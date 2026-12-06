namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Release manifest ↔ Control Plane catalog preflight sonucu.</summary>
public sealed record ZestReleasePreflightResult(
    bool Passed,
    IReadOnlyList<string> Messages);

/// <summary>
/// Host / contracts / schema / modules / widgets uyum + çakışma preflight.
/// Update pipeline <c>IUpdatePreflight</c> ile çapraz bağlanabilir.
/// </summary>
public interface IZestReleasePreflight
{
    Task<ZestReleasePreflightResult> RunAsync(
        ZestReleaseManifest manifest,
        CancellationToken cancellationToken = default);
}
