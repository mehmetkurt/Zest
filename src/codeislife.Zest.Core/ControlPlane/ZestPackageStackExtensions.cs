using System.Reflection;
using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// CP8 — Host thin bootstrap: Feature/Widget/Theme + Asset + Control Plane tek çağrı.
/// Assembly listesi host’ta <c>ZestStandardPackageAssemblies</c> ile tutulur.
/// </summary>
public static class ZestPackageStackExtensions
{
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
