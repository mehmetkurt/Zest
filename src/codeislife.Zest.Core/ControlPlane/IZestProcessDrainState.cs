namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Process-level drain bayrağı — proxy cutover öncesi <c>/health/ready</c> kırmızı (CPH-D1).
/// Feature Drain FSM’den ayrı; ApplicationStopping’te set edilir.
/// </summary>
public interface IZestProcessDrainState
{
    /// <summary>true ⇒ readiness not-ready (trafik verme).</summary>
    bool IsStopping { get; }

    /// <summary>Stopping işaretle (idempotent).</summary>
    void MarkStopping();
}

/// <inheritdoc cref="IZestProcessDrainState" />
public sealed class ZestProcessDrainState : IZestProcessDrainState
{
    private int _stopping;

    public bool IsStopping => Volatile.Read(ref _stopping) != 0;

    public void MarkStopping() => Interlocked.Exchange(ref _stopping, 1);
}
