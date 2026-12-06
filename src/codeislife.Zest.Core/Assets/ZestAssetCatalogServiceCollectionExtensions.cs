using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Core.Assets;

/// <summary>Asset catalog + URL builder + Admin/Public injector DI.</summary>
public static class ZestAssetCatalogServiceCollectionExtensions
{
    /// <summary>
    /// <see cref="IZestAssetCatalog"/> · <see cref="IZestAssetUrlBuilder"/> ·
    /// Admin/Public injector’ları kaydeder. Feature/Widget registry yoksa catalog boş döner.
    /// </summary>
    public static IServiceCollection AddZestAssetCatalog(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IZestAssetUrlBuilder, ZestAssetUrlBuilder>();
        services.TryAddSingleton<IZestAssetCatalog, ZestAssetCatalog>();
        services.TryAddSingleton<IZestAdminAssetInjector, ZestAdminAssetInjector>();
        services.TryAddSingleton<IZestPublicAssetInjector, ZestPublicAssetInjector>();
        return services;
    }
}
