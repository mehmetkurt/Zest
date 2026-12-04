using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Installation options + disk marker state. Wizard / gate / restart OUT (Faz 0).
/// </summary>
public static class ZestInstallationServiceCollectionExtensions
{
    /// <summary>
    /// <c>Zest:Installation</c> bind + <see cref="IZestInstallationState"/> (disk).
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
        return services;
    }
}
