using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Boot’ta fingerprint yayımla; peer drift + FailFastOnBoot ⇒ process fail (CPH-DB0).
/// </summary>
public sealed class ZestSharedCmsGuardHostedService(
    IZestSharedCmsGuard guard,
    IOptions<ZestSharedCmsOptions> options,
    ILogger<ZestSharedCmsGuardHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var opts = options.Value;
        if (!opts.Enabled)
        {
            logger.LogInformation("Shared-CMS guard kapalı — atlandı.");
            return;
        }

        await guard.PublishAsync(cancellationToken).ConfigureAwait(false);
        var result = await guard.EvaluateAsync(cancellationToken).ConfigureAwait(false);
        if (result.Consistent)
        {
            logger.LogInformation("{Message}", result.Message);
            return;
        }

        logger.LogError("{Message}", result.Message);
        if (opts.FailFastOnBoot)
        {
            throw new InvalidOperationException(
                result.Message ?? "Shared-CS/Provider drift — boot fail-fast (CPH-DB0).");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
