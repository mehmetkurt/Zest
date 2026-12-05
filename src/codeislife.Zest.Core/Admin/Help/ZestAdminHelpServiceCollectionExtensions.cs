using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Core.Admin.Help;

public static class ZestAdminHelpServiceCollectionExtensions
{
    /// <summary>Admin bağlamsal yardım registry.</summary>
    public static IServiceCollection AddZestAdminHelp(this IServiceCollection services)
    {
        services.TryAddSingleton<IZestAdminHelpRegistry, ZestAdminHelpRegistry>();
        return services;
    }

    public static IServiceCollection AddZestAdminHelpContributor<TContributor>(
        this IServiceCollection services)
        where TContributor : class, IZestAdminHelpContributor
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IZestAdminHelpContributor, TContributor>());
        return services;
    }
}
