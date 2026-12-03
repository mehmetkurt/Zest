using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

public static class ZestFeatureServiceCollectionExtensions
{
    /// <summary>
    /// Feature host oluşturur, verilen Feature'ları kaydeder ve DI'ya uygular.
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
}
