using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Control Plane DI — Catalog + Registry + Release + Readiness.</summary>
public static class ZestPackageControlPlaneServiceCollectionExtensions
{
    /// <summary>
    /// <see cref="IZestPackageControlPlane"/> / <see cref="IZestPackageCatalog"/> +
    /// <see cref="IZestReleasePreflight"/> / <see cref="IZestReadinessProbe"/> kaydı.
    /// Feature / Widget / Theme registry yoksa ilgili dilimler boş kalır (breaking yok).
    /// </summary>
    public static IServiceCollection AddZestPackageControlPlane(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddOptions<ZestReadinessOptions>();
        // Host appsettings ile ezilir; testlerde DB ping varsayılan kapalı değil — probe optsiz çalışsın diye Configure no-op.
        services.Configure<ZestReadinessOptions>(_ => { });
        services.TryAddSingleton<ZestPackageControlPlane>();
        services.TryAddSingleton<IZestPackageControlPlane>(sp =>
            sp.GetRequiredService<ZestPackageControlPlane>());
        services.TryAddSingleton<IZestPackageCatalog>(sp =>
            sp.GetRequiredService<ZestPackageControlPlane>());
        services.TryAddSingleton<IZestReleasePreflight, ZestReleasePreflight>();
        services.TryAddSingleton<IZestReadinessProbe, ZestControlPlaneReadinessProbe>();
        return services;
    }

    /// <summary>CPH-R1 — <c>Zest:Readiness</c> bind (host Program / Infrastructure).</summary>
    public static IServiceCollection ConfigureZestReadiness(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        services.Configure<ZestReadinessOptions>(configuration.GetSection(ZestReadinessOptions.SectionName));
        return services;
    }
}

/// <summary>Control Plane doğrulama / Use noktası.</summary>
public static class ZestPackageControlPlaneHostApplicationExtensions
{
    /// <summary>
    /// Control Plane’in DI’da olduğunu doğrular (WebApplication / Generic Host).
    /// </summary>
    public static THost UseZestPackageControlPlane<THost>(this THost host)
        where THost : IHost
    {
        ArgumentNullException.ThrowIfNull(host);
        _ = host.Services.GetRequiredService<IZestPackageControlPlane>();
        return host;
    }
}
