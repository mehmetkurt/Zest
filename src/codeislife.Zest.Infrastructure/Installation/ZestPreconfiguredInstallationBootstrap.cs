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
/// Faz 1 — Preconfigured bootstrap: Mode=Preconfigured veya
/// <c>ZEST_INSTALLATION_COMPLETED</c> → geçerli Provider/CS ile marker <c>completed</c>.
/// Wizard / gate / UI yazma OUT.
/// </summary>
public sealed class ZestPreconfiguredInstallationBootstrap(
    IZestInstallationState state,
    IOptions<ZestInstallationOptions> installationOptions,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IConfiguration configuration,
    ILogger<ZestPreconfiguredInstallationBootstrap> logger,
    IServiceProvider services) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        var persistence = persistenceOptions.Value;
        var existing = await state.ReadAsync(cancellationToken).ConfigureAwait(false);
        var envCompleted = ZestInstallationEnv.IsCompletedFromEnvironment();
        var valid = HasValidPersistenceConfig(persistence, configuration);

        var decision = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            install.Mode,
            envCompleted,
            existing,
            valid);

        if (decision.Action == ZestPreconfiguredBootstrapAction.None)
            return;

        if (decision.Action == ZestPreconfiguredBootstrapAction.Fail)
        {
            throw new InvalidOperationException(
                decision.Error
                ?? "Zest installation Preconfigured bootstrap başarısız.");
        }

        var auth = services.GetService<IOptions<ZestAuthOptions>>()?.Value;
        var marker = new ZestInstallationMarker
        {
            Version = 1,
            Status = "completed",
            CompletedUtc = DateTimeOffset.UtcNow,
            PersistenceProvider = persistence.Provider.ToString(),
            IdentityStore = auth?.IdentityStore.ToString(),
            AuthMode = auth?.Mode.ToString(),
            RecipeApplied = null,
            Source = ZestInstallationSource.Preconfigured
        };

        await state.WriteAsync(marker, cancellationToken).ConfigureAwait(false);
        logger.LogInformation(
            "Zest installation Preconfigured bootstrap: marker completed yazıldı ({Path}). Mode={Mode}, EnvCompleted={Env}, Provider={Provider}",
            state.ResolvedPath,
            install.Mode,
            envCompleted,
            persistence.Provider);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// Provider bilinen + CS çözülebilir (Sqlite varsayılan CS kabul).
    /// </summary>
    public static bool HasValidPersistenceConfig(
        ZestPersistenceOptions persistence,
        IConfiguration? configuration)
    {
        if (!Enum.IsDefined(persistence.Provider))
            return false;

        var connectionName = string.IsNullOrWhiteSpace(persistence.ConnectionStringName)
            ? "Zest"
            : persistence.ConnectionStringName.Trim();

        var cs = configuration?.GetConnectionString(connectionName);
        if (!string.IsNullOrWhiteSpace(cs))
            return true;

        // Sqlite: AddZestPersistence varsayılan ../../zest.shared.db (shared CMS) kullanır.
        return persistence.Provider == ZestPersistenceProvider.Sqlite;
    }
}
