using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Installation options + disk marker state + Preconfigured bootstrap.
/// Wizard / gate / UI yazma OUT.
/// </summary>
public static class ZestInstallationServiceCollectionExtensions
{
    /// <summary>
    /// <c>Zest:Installation</c> bind + <see cref="IZestInstallationState"/> (disk)
    /// + <see cref="ZestPreconfiguredInstallationBootstrap"/>.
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
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestPreconfiguredInstallationBootstrap>());
        return services;
    }
}
