using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Restart protokolü — marker <c>pending-restart</c> iken geçerli Provider/CS yüklüyse
/// <c>completed</c> yazar. Wizard <see cref="IZestProcessRestarter"/> ile process’i yeniler.
/// </summary>
public sealed class ZestInstallationRestartCompleter(
    IZestInstallationState state,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IConfiguration configuration,
    ILogger<ZestInstallationRestartCompleter> logger,
    IServiceProvider services) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var existing = await state.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (existing is null)
            return;

        if (!string.Equals(
                existing.Status,
                ZestInstallationStatuses.PendingRestart,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var persistence = persistenceOptions.Value;
        if (!ZestPreconfiguredInstallationBootstrap.HasValidPersistenceConfig(persistence, configuration))
        {
            logger.LogWarning(
                "Zest installation pending-restart: geçerli Persistence/CS yok — marker tamamlanmadı ({Path}).",
                state.ResolvedPath);
            return;
        }

        var auth = services.GetService<IOptions<ZestAuthOptions>>()?.Value;
        var marker = new ZestInstallationMarker
        {
            Version = existing.Version <= 0 ? 1 : existing.Version,
            Status = ZestInstallationStatuses.Completed,
            CompletedUtc = DateTimeOffset.UtcNow,
            PersistenceProvider = persistence.Provider.ToString(),
            IdentityStore = auth?.IdentityStore.ToString() ?? existing.IdentityStore,
            AuthMode = auth?.Mode.ToString() ?? existing.AuthMode,
            RecipeApplied = existing.RecipeApplied,
            PendingRecipe = existing.PendingRecipe,
            Source = string.IsNullOrWhiteSpace(existing.Source)
                ? ZestInstallationSource.Wizard
                : existing.Source
        };

        await state.WriteAsync(marker, cancellationToken).ConfigureAwait(false);
        logger.LogInformation(
            "Zest installation restart protokolü: pending-restart → completed ({Path}). Provider={Provider}",
            state.ResolvedPath,
            persistence.Provider);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
