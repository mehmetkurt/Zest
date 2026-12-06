namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Drain / graceful shutdown (CPH-D1). Yapılandırma: <c>Zest:Drain</c>.
/// </summary>
public sealed class ZestDrainOptions
{
    public const string SectionName = "Zest:Drain";

    /// <summary>
    /// <c>ApplicationStopping</c> sonrası not-ready + feature drain; StopAsync’ten önce grace (ms).
    /// </summary>
    public int GracePeriodMs { get; set; } = 3000;

    /// <summary>
    /// <see cref="Microsoft.Extensions.Hosting.HostOptions.ShutdownTimeout"/> (saniye).
    /// </summary>
    public int ShutdownTimeoutSeconds { get; set; } = 30;
}
