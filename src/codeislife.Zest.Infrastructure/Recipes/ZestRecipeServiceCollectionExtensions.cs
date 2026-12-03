using codeislife.Zest.Core.Recipes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Recipes;

public static class ZestRecipeServiceCollectionExtensions
{
    /// <summary>
    /// Recipe katalog + executor + opsiyonel startup apply. Marketplace yok.
    /// </summary>
    public static IServiceCollection AddZestRecipes(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? rootPath = null)
    {
        if (configuration is not null)
            services.Configure<ZestRecipeOptions>(configuration.GetSection(ZestRecipeOptions.SectionName));
        else
            services.Configure<ZestRecipeOptions>(_ => { });

        if (!string.IsNullOrWhiteSpace(rootPath))
        {
            services.PostConfigure<ZestRecipeOptions>(options =>
            {
                options.RootPath = rootPath;
            });
        }

        services.TryAddSingleton<IZestRecipeCatalog, ZestRecipeCatalog>();
        services.TryAddSingleton<IZestRecipeExecutor, ZestRecipeExecutor>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestRecipeHostedService>());
        return services;
    }
}
