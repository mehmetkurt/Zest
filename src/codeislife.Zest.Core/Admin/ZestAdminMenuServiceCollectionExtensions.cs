using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Core.Admin;

public static class ZestAdminMenuServiceCollectionExtensions
{
    /// <summary>Admin menü registry — Feature host’tan sonra kaydedilir.</summary>
    public static IServiceCollection AddZestAdminMenu(this IServiceCollection services)
    {
        services.TryAddSingleton<IZestAdminMenuRegistry, ZestAdminMenuRegistry>();
        return services;
    }

    public static IServiceCollection AddZestAdminMenuContributor<TContributor>(
        this IServiceCollection services)
        where TContributor : class, IZestAdminMenuContributor
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IZestAdminMenuContributor, TContributor>());
        return services;
    }
}
