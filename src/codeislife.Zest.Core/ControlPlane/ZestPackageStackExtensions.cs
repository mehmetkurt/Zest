using System.Reflection;
using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// CP8 — Host thin bootstrap: Feature/Widget/Theme + Asset + Control Plane tek çağrı.
/// Assembly kaynağı: <see cref="ZestPackageAssemblyDiscovery"/> (sabit typeof listesi yok).
/// </summary>
public static class ZestPackageStackExtensions
{
    /// <summary>
    /// ContentRoot + <c>Zest:Packages</c> ile dinamik keşif → Themes → Features → Widgets → Asset → Control Plane.
    /// Admin ve Public aynı overload’ı kullanır.
    /// </summary>
    public static IServiceCollection AddZestPackageStack(
        this IServiceCollection services,
        IHostEnvironment environment,
        IConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(environment);

        var discovered = ZestPackageAssemblyDiscovery.Discover(
            configuration,
            environment.ContentRootPath);
        return services.AddZestPackageStack(
            discovered.Features,
            discovered.Widgets,
            discovered.Themes);
    }

    /// <summary>
    /// Önceden keşfedilmiş / test assembly listesi ile stack.
    /// </summary>
    public static IServiceCollection AddZestPackageStack(
        this IServiceCollection services,
        ZestDiscoveredPackageAssemblies discovered)
    {
        ArgumentNullException.ThrowIfNull(discovered);
        return services.AddZestPackageStack(
            discovered.Features,
            discovered.Widgets,
            discovered.Themes);
    }

    /// <summary>
    /// Themes (opsiyonel) → Features → Widgets → Asset catalog → Control Plane (+ release/readiness).
    /// </summary>
    public static IServiceCollection AddZestPackageStack(
        this IServiceCollection services,
        Assembly[] featureAssemblies,
        Assembly[] widgetAssemblies,
        Assembly[]? themeAssemblies = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(featureAssemblies);
        ArgumentNullException.ThrowIfNull(widgetAssemblies);

        if (themeAssemblies is { Length: > 0 })
            services.AddZestThemesFromAssemblies(themeAssemblies);

        services.AddZestFeaturesFromAssemblies(featureAssemblies);
        services.AddZestWidgetStrategiesFromAssemblies(widgetAssemblies);
        services.AddZestAssetCatalog();
        services.AddZestPackageControlPlane();
        return services;
    }
}
