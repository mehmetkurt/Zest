using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.Widgets;

/// <summary>Widget strategy discovery / DI kayıtları.</summary>
public static class ZestWidgetServiceCollectionExtensions
{
    /// <summary>
    /// Tek bir <see cref="IWidgetRenderingStrategy"/> tipini DI’ya ekler.
    /// </summary>
    public static IServiceCollection AddZestWidgetStrategy<TStrategy>(this IServiceCollection services)
        where TStrategy : class, IWidgetRenderingStrategy
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IWidgetRenderingStrategy, TStrategy>());
        return services;
    }

    /// <summary>
    /// Verilen assembly’lerde <see cref="IWidgetRenderingStrategy"/> uygulamalarını keşfeder ve kaydeder.
    /// </summary>
    public static IServiceCollection AddZestWidgetStrategiesFromAssemblies(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        foreach (var type in ZestWidgetDiscovery.DiscoverStrategyTypes(assemblies))
        {
            services.TryAddEnumerable(ServiceDescriptor.Singleton(typeof(IWidgetRenderingStrategy), type));
        }

        return services;
    }
}

/// <summary>Widget registry doğrulama / Use noktası.</summary>
public static class ZestWidgetHostApplicationExtensions
{
    /// <summary>
    /// Widget strategy registry’nin DI’da olduğunu doğrular (WebApplication / Generic Host).
    /// </summary>
    public static THost UseZestWidgets<THost>(this THost host)
        where THost : IHost
    {
        ArgumentNullException.ThrowIfNull(host);
        _ = host.Services.GetRequiredService<IWidgetStrategyRegistry>();
        return host;
    }
}
