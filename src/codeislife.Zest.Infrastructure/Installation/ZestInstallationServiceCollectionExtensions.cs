using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Installation options + disk marker + overlay writer + Preconfigured/restart/recipe hosted services.
/// Wizard save → <see cref="IZestProcessRestarter"/> (spawn + stop). Marketplace OUT.
/// </summary>
public static class ZestInstallationServiceCollectionExtensions
{
    /// <summary>
    /// <c>Zest:Installation</c> bind + state + config writer + bootstrap/restart/pending-recipe + process restarter.
    /// </summary>
    public static IServiceCollection AddZestInstallation(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        if (configuration is not null)
            services.Configure<ZestInstallationOptions>(configuration.GetSection(ZestInstallationOptions.SectionName));
        else
            services.Configure<ZestInstallationOptions>(_ => { });

        services.TryAddSingleton<IZestInstallationState, FileZestInstallationState>();
        services.TryAddSingleton<IZestInstallationConfigWriter, FileZestInstallationConfigWriter>();
        services.TryAddSingleton<IZestInstallationConnectionProbe, ZestInstallationConnectionProbe>();
        services.TryAddSingleton<IZestProcessRestarter, ZestProcessRestarter>();
        services.TryAddSingleton<ZestInstallationConfigExporter>();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestPreconfiguredInstallationBootstrap>());
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestInstallationRestartCompleter>());
        // RestartCompleter’dan sonra: completed + PendingRecipe → IZestRecipeExecutor bir kez.
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestInstallationPendingRecipeHook>());
        return services;
    }
}
