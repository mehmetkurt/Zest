using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Canvas;
using codeislife.Zest.Infrastructure.Contents;
using codeislife.Zest.Infrastructure.Forms;
using codeislife.Zest.Infrastructure.Installation;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Recipes;
using codeislife.Zest.Infrastructure.Seo;
using codeislife.Zest.Infrastructure.Settings;
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Infrastructure.Updates;
using codeislife.Zest.Infrastructure.Widgets;
using codeislife.Zest.Theme.Default;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Hosting;

public static class ZestInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Update pipeline + tema + pane assignment + aktif tema store + disk blob + disk backup + site/culture context + pluggable persistence (<c>Zest:Persistence:Provider</c>; bugün Sqlite) + installation marker state.
    /// </summary>
    public static IServiceCollection AddZestInfrastructure(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? connectionString = null)
    {
        services.AddZestInfrastructureStubs(
            includeInMemoryLedger: false,
            includeInMemoryBlob: false,
            configuration: configuration);
        services.AddZestDiskBlobStorage(configuration);
        services.AddZestDiskBackup(configuration, connectionString: connectionString);
        services.AddZestPersistence(configuration, connectionString);
        services.AddZestFormsNotify(configuration);
        services.AddZestMediaOptions(configuration);
        services.AddZestInstallation(configuration);
        return services;
    }

    /// <summary>Medya alt hard gate — <c>Zest:Media:RequireAlt</c> (varsayılan soft).</summary>
    public static IServiceCollection AddZestMediaOptions(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        if (configuration is not null)
            services.Configure<ZestMediaOptions>(configuration.GetSection(ZestMediaOptions.SectionName));
        else
            services.Configure<ZestMediaOptions>(_ => { });
        return services;
    }

    /// <summary>
    /// Form submit outbound notify — <c>Zest:Forms:Notify</c> webhook/SMTP; best-effort.
    /// Admin overlay: <see cref="IZestFormsNotifySettingsStore"/> (EF veya in-memory).
    /// </summary>
    public static IServiceCollection AddZestFormsNotify(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        if (configuration is not null)
            services.Configure<ZestFormsNotifyOptions>(configuration.GetSection(ZestFormsNotifyOptions.SectionName));
        else
            services.Configure<ZestFormsNotifyOptions>(_ => { });

        services.TryAddSingleton<IZestFormsNotifySettingsStore, InMemoryZestFormsNotifySettingsStore>();
        services.TryAddSingleton<IZestFormsNotifySettings, ZestFormsNotifySettings>();
        services.AddHttpClient(FormSubmissionNotifier.HttpClientName);
        services.AddSingleton<IFormSubmissionNotifier, FormSubmissionNotifier>();
        return services;
    }

    /// <summary>
    /// Disk <see cref="IBlobStorage"/> — <c>Zest:BlobStorage:RootPath</c> (varsayılan <c>zest-blobs</c>). S3 yok.
    /// </summary>
    public static IServiceCollection AddZestDiskBlobStorage(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? rootPath = null)
    {
        if (configuration is not null)
            services.Configure<ZestBlobStorageOptions>(configuration.GetSection(ZestBlobStorageOptions.SectionName));
        else
            services.Configure<ZestBlobStorageOptions>(_ => { });

        if (!string.IsNullOrWhiteSpace(rootPath))
        {
            services.PostConfigure<ZestBlobStorageOptions>(options =>
            {
                options.RootPath = rootPath;
            });
        }

        services.AddSingleton<IBlobStorage, DiskBlobStorage>();
        return services;
    }

    /// <summary>
    /// Disk <see cref="IBackupService"/> — <c>Zest:Backup:RootPath</c> (varsayılan <c>zest-backups</c>).
    /// DB + blob + content artifact; Restore gerçek dosya. Kör auto-update yok.
    /// </summary>
    public static IServiceCollection AddZestDiskBackup(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? rootPath = null,
        string? connectionString = null)
    {
        if (configuration is not null)
            services.Configure<ZestBackupOptions>(configuration.GetSection(ZestBackupOptions.SectionName));
        else
            services.Configure<ZestBackupOptions>(_ => { });

        if (!string.IsNullOrWhiteSpace(rootPath) || !string.IsNullOrWhiteSpace(connectionString))
        {
            services.PostConfigure<ZestBackupOptions>(options =>
            {
                if (!string.IsNullOrWhiteSpace(rootPath))
                    options.RootPath = rootPath;
                if (!string.IsNullOrWhiteSpace(connectionString))
                    options.ConnectionString = connectionString;
            });
        }

        services.AddSingleton<IBackupService>(sp =>
        {
            var backupOptions = sp.GetRequiredService<IOptions<ZestBackupOptions>>();
            var blobOptions = sp.GetRequiredService<IOptions<ZestBlobStorageOptions>>();
            var config = sp.GetService<IConfiguration>();
            return new DiskBackupService(
                backupOptions,
                blobOptions,
                config,
                sp.GetService<IDynamicPageRepository>(),
                sp.GetService<IMediaAssetRepository>(),
                sp.GetService<IFormDefinitionRepository>(),
                sp.GetService<IFormSubmissionRepository>(),
                sp.GetService<IContentTypeRepository>());
        });
        return services;
    }

    /// <summary>
    /// Test / stub yüzeyi — kalıcılık yok. Ledger varsayılan in-memory; blob varsayılan in-memory.
    /// </summary>
    public static IServiceCollection AddZestInfrastructureStubs(
        this IServiceCollection services,
        bool includeInMemoryLedger = true,
        bool includeInMemoryBlob = true,
        IConfiguration? configuration = null)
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
            var emc = sp.GetService<IZestExpandMigrateContractChecklist>();
            return new FeatureAwareUpdatePreflight(features, themeValidator, themes, emc);
        });
        services.AddSingleton<IUpdatePipeline, UpdatePipeline>();
        if (includeInMemoryBlob)
            services.AddSingleton<IBlobStorage, InMemoryBlobStorage>();
        services.AddSingleton<IMediaTransformPipeline, ImageSharpMediaTransformPipeline>();
        services.AddZestSiteAndCulture();
        services.TryAddSingleton<IZestCanvasPatternCatalog, StubZestCanvasPatternCatalog>();
        services.AddZestThemes(configuration);
        services.AddZestRecipes(configuration);
        return services;
    }

    /// <summary>
    /// Tema registry + pane assignment + Public render yüzeyi (marketplace yok).
    /// Keşif: <c>AddZestTheme&lt;T&gt;</c> / <c>AddZestThemesFromAssemblies</c>; Default yoksa otomatik eklenir.
    /// </summary>
    public static IServiceCollection AddZestThemes(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        if (configuration is not null)
            services.Configure<ZestThemeOptions>(configuration.GetSection(ZestThemeOptions.SectionName));
        else
            services.Configure<ZestThemeOptions>(_ => { });

        services.TryAddSingleton<IThemeActivationValidator, PassThroughThemeActivationValidator>();
        services.TryAddSingleton<IThemePageRenderer, DefaultThemePageRenderer>();
        services.TryAddSingleton<IActiveThemeStore, InMemoryActiveThemeStore>();
        services.TryAddSingleton<IPaneAssignmentRepository, InMemoryPaneAssignmentRepository>();
        services.TryAddSingleton<IPaneRegionAssignmentStore, PaneRegionAssignmentStore>();
        services.AddZestWidgets();
        services.TryAddSingleton<IPublicLivePageRenderer, PublicLivePageRenderer>();
        services.TryAddSingleton<PublicEditorDraftRenderer>();
        services.TryAddSingleton<IZestPublicSeoComposer, ZestPublicSeoComposer>();
        services.TryAddSingleton<IZestSitemapBuilder, ZestSitemapBuilder>();

        // Default yoksa ekle — host ikinci temayı AddZestThemesFromAssemblies ile getirir.
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IZestThemeRegistration, ZestThemeRegistration<DefaultZestTheme>>());

        services.TryAddSingleton<IZestThemeRegistry>(sp =>
        {
            var registry = new ZestThemeRegistry(
                sp.GetRequiredService<IThemeActivationValidator>(),
                sp.GetRequiredService<IActiveThemeStore>());
            foreach (var registration in sp.GetServices<IZestThemeRegistration>())
            {
                var theme = registration.Theme;
                if (registry.GetTheme(theme.Manifest.Id) is null)
                    registry.Register(theme);
            }

            if (registry.Themes.Count == 0)
                throw new InvalidOperationException("Hiç tema kayıtlı değil.");

            // Store'da (Admin→Public paylaşılan) değer varsa onu koru; yoksa config/Default.
            var store = sp.GetRequiredService<IActiveThemeStore>();
            var stored = store.GetActiveThemeId();
            if (!string.IsNullOrWhiteSpace(stored) && registry.GetTheme(stored) is not null)
            {
                registry.SetActive(stored);
            }
            else
            {
                var options = sp.GetRequiredService<IOptions<ZestThemeOptions>>().Value;
                var preferred = options.ActiveThemeId;
                if (!string.IsNullOrWhiteSpace(preferred) && registry.GetTheme(preferred) is not null)
                    registry.SetActive(preferred);
                else
                {
                    var defaultTheme = registry.GetTheme("Zest.Theme.Default") ?? registry.Themes[0];
                    registry.SetActive(defaultTheme.Manifest.Id);
                }
            }

            return registry;
        });
        services.TryAddSingleton<IZestTheme, ActiveZestTheme>();
        return services;
    }
}
