using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Infrastructure.Contents;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Infrastructure.Updates;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Hosting;

public static class ZestInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Update pipeline + tema + blob + site/culture context + EF SQLite kalıcılık (Pages/Media/Forms/Ledger).
    /// </summary>
    public static IServiceCollection AddZestInfrastructure(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? connectionString = null)
    {
        services.AddZestInfrastructureStubs(includeInMemoryLedger: false);
        services.AddZestPersistence(configuration, connectionString);
        return services;
    }

    /// <summary>
    /// Test / stub yüzeyi — kalıcılık yok. Ledger varsayılan in-memory.
    /// </summary>
    public static IServiceCollection AddZestInfrastructureStubs(
        this IServiceCollection services,
        bool includeInMemoryLedger = true)
    {
        if (includeInMemoryLedger)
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
        services.AddSingleton<IMediaTransformPipeline, ImageSharpMediaTransformPipeline>();
        services.AddZestSiteAndCulture();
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
        services.AddSingleton<ICanvasHtmlRenderer, BuiltinCanvasHtmlRenderer>();
        services.AddSingleton<IPublicLivePageRenderer, PublicLivePageRenderer>();
        return services;
    }
}
