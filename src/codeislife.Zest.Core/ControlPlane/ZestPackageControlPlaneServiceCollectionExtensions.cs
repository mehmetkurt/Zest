using Microsoft.Extensions.Configuration;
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
        services.Configure<ZestReadinessOptions>(_ => { });
        services.AddOptions<ZestDrainOptions>();
        services.Configure<ZestDrainOptions>(_ => { });
        services.AddOptions<ZestExpandMigrateContractOptions>();
        services.Configure<ZestExpandMigrateContractOptions>(_ => { });
        services.TryAddSingleton<IZestProcessDrainState, ZestProcessDrainState>();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IHostedService, ZestProcessDrainHostedService>());
        services.TryAddSingleton<ZestPackageControlPlane>();
        services.TryAddSingleton<IZestPackageControlPlane>(sp =>
            sp.GetRequiredService<ZestPackageControlPlane>());
        services.TryAddSingleton<IZestPackageCatalog>(sp =>
            sp.GetRequiredService<ZestPackageControlPlane>());
        services.TryAddSingleton<IZestExpandMigrateContractChecklist, ZestExpandMigrateContractChecklist>();
        services.TryAddSingleton<IZestReleasePreflight, ZestReleasePreflight>();
        services.TryAddSingleton<IZestReadinessProbe, ZestControlPlaneReadinessProbe>();
        return services;
    }

    /// <summary>ZD-EMC — <c>Zest:Schema</c> (AllowContract / drain / rollback penceresi).</summary>
    public static IServiceCollection ConfigureZestSchema(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        services.Configure<ZestExpandMigrateContractOptions>(
            configuration.GetSection(ZestExpandMigrateContractOptions.SectionName));
        return services;
    }

    /// <summary>CPH-D1 — Drain options + <c>HostOptions.ShutdownTimeout</c>.</summary>
    public static IServiceCollection ConfigureZestDrain(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        services.Configure<ZestDrainOptions>(configuration.GetSection(ZestDrainOptions.SectionName));
        var section = configuration.GetSection(ZestDrainOptions.SectionName);
        var seconds = section.GetValue("ShutdownTimeoutSeconds", 30);
        services.Configure<HostOptions>(o =>
            o.ShutdownTimeout = TimeSpan.FromSeconds(Math.Clamp(seconds, 5, 300)));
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
