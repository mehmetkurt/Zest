using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Core.ContentTypes;

public static class ZestContentTypeSeedServiceCollectionExtensions
{
    /// <summary>Feature content-type seed contributor kaydı.</summary>
    public static IServiceCollection AddZestContentTypeSeedContributor<TContributor>(
        this IServiceCollection services)
        where TContributor : class, IContentTypeSeedContributor
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IContentTypeSeedContributor, TContributor>());
        return services;
    }
}
