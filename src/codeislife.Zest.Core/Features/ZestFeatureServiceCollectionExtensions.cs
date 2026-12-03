using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.Features;

public static class ZestFeatureServiceCollectionExtensions
{
    /// <summary>
    /// Feature host oluşturur, verilen Feature’ları kaydeder ve DI + lifecycle hosted service ekler.
    /// </summary>
    public static IServiceCollection AddZestFeatures(
        this IServiceCollection services,
        Action<ZestFeatureHost> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var host = new ZestFeatureHost();
        configure(host);
        host.ConfigureServices(services);
        return services;
    }

    /// <summary>
    /// Tek bir Feature tipini kaydeder.
    /// </summary>
    public static IServiceCollection AddZestFeature<TFeature>(this IServiceCollection services)
        where TFeature : class, IZestFeature, new()
    {
        return services.AddZestFeatures(host => host.AddFeature<TFeature>());
    }

    /// <summary>
    /// Verilen assembly’lerde <see cref="IZestFeature"/> uygulamalarını keşfeder ve kaydeder.
    /// </summary>
    public static IServiceCollection AddZestFeaturesFromAssemblies(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        return services.AddZestFeatures(host => host.AddFeaturesFromAssemblies(assemblies));
    }
}

/// <summary>
/// Host wiring — Feature lifecycle <see cref="IHostedService"/> ile AddZestFeatures* sırasında bağlanır;
/// bu metot registry doğrulaması / açık Use noktasıdır.
/// </summary>
public static class ZestFeatureHostApplicationExtensions
{
    /// <summary>
    /// Feature registry’nin DI’da olduğunu doğrular (WebApplication / Generic Host).
    /// </summary>
    public static THost UseZestFeatures<THost>(this THost host)
        where THost : IHost
    {
        ArgumentNullException.ThrowIfNull(host);
        _ = host.Services.GetRequiredService<IZestFeatureRegistry>();
        return host;
    }
}
