using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Infrastructure.Updates;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Hosting;

public static class ZestInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddZestInfrastructureStubs(this IServiceCollection services)
    {
        services.AddSingleton<IMigrationLedger, InMemoryMigrationLedger>();
        services.AddSingleton<IBackupService, InMemoryBackupService>();
        services.AddSingleton<IUpdateLock, InMemoryUpdateLock>();
        services.AddSingleton<IUpdateQuarantine, InMemoryUpdateQuarantine>();
        services.AddSingleton<ISchemaMigration, CoreBaselineMigration>();
        services.AddSingleton<ISchemaMigration, CoreUpdateSurfaceMigration>();
        services.AddSingleton<IUpdateVerifier, LedgerAwareUpdateVerifier>();
        services.AddSingleton<IUpdatePreflight>(sp =>
        {
            var features = sp.GetService<IZestFeatureRegistry>();
            var themeValidator = sp.GetService<IThemeActivationValidator>();
            var themes = sp.GetService<IZestThemeRegistry>();
            return new FeatureAwareUpdatePreflight(features, themeValidator, themes);
        });
        services.AddSingleton<IUpdatePipeline, UpdatePipeline>();
        services.AddSingleton<IBlobStorage, InMemoryBlobStorage>();
        services.AddZestThemes();
        return services;
    }

    /// <summary>
    /// Default tema + registry + Public render yüzeyi (marketplace yok).
    /// </summary>
    public static IServiceCollection AddZestThemes(this IServiceCollection services)
    {
        services.AddSingleton<IThemeActivationValidator, PassThroughThemeActivationValidator>();
        services.AddSingleton<DefaultZestTheme>();
        services.AddSingleton<IZestThemeRegistry>(sp =>
        {
            var registry = new ZestThemeRegistry(sp.GetRequiredService<IThemeActivationValidator>());
            var defaultTheme = sp.GetRequiredService<DefaultZestTheme>();
            registry.Register(defaultTheme);
            registry.SetActive(defaultTheme.Manifest.Id);
            return registry;
        });
        services.AddSingleton<IZestTheme>(sp => sp.GetRequiredService<IZestThemeRegistry>().GetActiveTheme());
        services.AddSingleton<IThemePageRenderer, DefaultThemePageRenderer>();
        return services;
    }
}
