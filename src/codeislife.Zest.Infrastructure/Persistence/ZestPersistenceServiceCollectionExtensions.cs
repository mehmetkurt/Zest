using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Persistence;

public static class ZestPersistenceServiceCollectionExtensions
{
    public const string DefaultConnectionName = "Zest";
    /// <summary>
    /// Repo-default shared Sqlite — Admin∥Public ContentRoot’tan <c>../../zest.shared.db</c>
    /// aynı mutlak dosyaya çözülür. Per-host <c>zest.db</c> → Shared-CS drift.
    /// </summary>
    public const string DefaultSqliteConnection = "Data Source=../../zest.shared.db";

    /// <summary>
    /// Pluggable CMS kalıcılık — <c>Zest:Persistence:Provider</c> ile seçilir.
    /// Wired: <see cref="ZestPersistenceProvider.Sqlite"/> (dev) ·
    /// <see cref="ZestPersistenceProvider.PostgreSql"/> · <see cref="ZestPersistenceProvider.MongoDb"/> (first-class CMS).
    /// Feature in-memory üzerine yazar (host’ta Features’tan önce çağır).
    /// CPH-DB0: <see cref="IZestSharedCmsGuard"/> + boot hosted service.
    /// </summary>
    public static IServiceCollection AddZestPersistence(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? connectionString = null)
    {
        var options = BindOptions(configuration);
        services.AddSingleton(options);
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = options.Provider;
            o.ConnectionStringName = options.ConnectionStringName;
        });

        if (configuration is not null)
        {
            services.Configure<ZestSharedCmsOptions>(configuration.GetSection(ZestSharedCmsOptions.SectionName));
            services.Configure<ZestMigrationOptions>(configuration.GetSection(ZestMigrationOptions.SectionName));
        }
        else
        {
            services.Configure<ZestSharedCmsOptions>(_ => { });
            services.Configure<ZestMigrationOptions>(_ => { });
        }

        services.TryAddSingleton<IZestSharedCmsGuard, FileZestSharedCmsGuard>();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<Microsoft.Extensions.Hosting.IHostedService, ZestSharedCmsGuardHostedService>());
        services.TryAddSingleton<IZestCmsConnectivity, ZestCmsConnectivity>();
        if (configuration is not null)
            services.Configure<codeislife.Zest.Core.ControlPlane.ZestReadinessOptions>(
                configuration.GetSection(codeislife.Zest.Core.ControlPlane.ZestReadinessOptions.SectionName));

        var connectionName = string.IsNullOrWhiteSpace(options.ConnectionStringName)
            ? DefaultConnectionName
            : options.ConnectionStringName.Trim();

        var cs = connectionString
                 ?? configuration?.GetConnectionString(connectionName)
                 ?? (options.Provider == ZestPersistenceProvider.Sqlite
                     ? DefaultSqliteConnection
                     : null);

        // ContentRoot burada yok; bare/host-folder legacy → göreli shared.
        // Host runtime ResolveForHost ContentRoot-aware absolute coerce yapar.
        if (options.Provider == ZestPersistenceProvider.Sqlite)
            cs = ZestSqliteConnectionString.CoerceSharedDefault(cs);

        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                $"Zest persistence connection string '{connectionName}' is missing " +
                $"(Provider={options.Provider}). Set ConnectionStrings:{connectionName}.");
        }

        var context = new ZestPersistenceRegistrationContext
        {
            Options = options,
            ConnectionString = cs,
            Configuration = configuration
        };

        ResolveRegistrar(options.Provider).Register(services, context);
        return services;
    }

    /// <summary>Provider → registrar. Bilinmeyen enum değeri fail-fast.</summary>
    public static IZestPersistenceRegistrar ResolveRegistrar(ZestPersistenceProvider provider) =>
        provider switch
        {
            ZestPersistenceProvider.Sqlite => new EfSqlitePersistenceRegistrar(),
            ZestPersistenceProvider.PostgreSql => new EfPostgreSqlPersistenceRegistrar(),
            ZestPersistenceProvider.MongoDb => new MongoPersistenceRegistrar(),
            _ => throw new NotSupportedException(
                $"Unknown Zest persistence provider '{provider}'. " +
                "Supported names: Sqlite, PostgreSql, MongoDb.")
        };

    private static ZestPersistenceOptions BindOptions(IConfiguration? configuration)
    {
        var options = configuration?.GetSection(ZestPersistenceOptions.SectionName)
                          .Get<ZestPersistenceOptions>()
                      ?? new ZestPersistenceOptions();

        if (string.IsNullOrWhiteSpace(options.ConnectionStringName))
            options.ConnectionStringName = DefaultConnectionName;

        return options;
    }
}
