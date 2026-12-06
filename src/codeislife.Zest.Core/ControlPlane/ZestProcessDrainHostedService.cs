using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// CPH-D1 sıra: ApplicationStopping → not-ready → BeginDrain → grace → (Host StopAsync devam).
/// </summary>
public sealed class ZestProcessDrainHostedService(
    IHostApplicationLifetime lifetime,
    IZestProcessDrainState drainState,
    IServiceProvider services,
    IOptions<ZestDrainOptions> options,
    ILogger<ZestProcessDrainHostedService> logger) : IHostedService
{
    private CancellationTokenRegistration _stoppingRegistration;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _stoppingRegistration = lifetime.ApplicationStopping.Register(OnStopping);
        logger.LogInformation(
            "Process drain kancası hazır (graceMs={Grace}, shutdownTimeoutSec={Timeout}). Sıra: Stopping→not-ready→Drain→grace→StopAsync.",
            options.Value.GracePeriodMs,
            options.Value.ShutdownTimeoutSeconds);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _stoppingRegistration.Dispose();
        return Task.CompletedTask;
    }

    private void OnStopping()
    {
        drainState.MarkStopping();
        logger.LogInformation("ApplicationStopping — process not-ready işaretlendi (CPH-D1).");

        try
        {
            var featureHost = services.GetService<ZestFeatureHost>();
            featureHost?.BeginDrainAllAsync(CancellationToken.None).GetAwaiter().GetResult();
            logger.LogInformation("Feature BeginDrainAll tamam (ApplicationStopping).");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "BeginDrainAll ApplicationStopping sırasında hata.");
        }

        var grace = Math.Clamp(options.Value.GracePeriodMs, 0, 120_000);
        if (grace > 0)
        {
            logger.LogInformation("Drain grace {GraceMs}ms…", grace);
            Thread.Sleep(grace);
        }
    }
}
