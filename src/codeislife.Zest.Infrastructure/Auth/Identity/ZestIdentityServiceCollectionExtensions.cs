using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Auth.Identity.Mongo;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// AspNetIdentity store wiring — <c>Zest:Auth:IdentityStore</c> seçici:
/// Relational → AddIdentity + EF (Sqlite/PostgreSQL); Mongo → custom document store.
/// </summary>
public static class ZestIdentityServiceCollectionExtensions
{
    public const string DefaultIdentityConnectionName = "ZestIdentity";
    public const string DefaultIdentitySqliteConnection = "Data Source=zest-identity.db";

    /// <summary>
    /// Mode=AspNetIdentity + HostWiringComplete — <paramref name="identityStore"/> ile A/B path.
    /// </summary>
    public static IServiceCollection AddZestIdentityStore(
        this IServiceCollection services,
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions,
        ZestIdentityStoreKind identityStore,
        Action<IdentityOptions>? configureIdentity = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(identityOptions);

        return identityStore switch
        {
            ZestIdentityStoreKind.Relational =>
                AddZestAspNetIdentityStore(services, configuration, identityOptions, configureIdentity)
                    .Services,
            ZestIdentityStoreKind.Mongo =>
                AddZestMongoAdminUserStore(services, configuration, identityOptions),
            _ => throw new NotSupportedException(
                $"Unknown Zest:Auth:IdentityStore '{identityStore}'. Supported: Relational, Mongo.")
        };
    }

    /// <summary>
    /// Path A — Identity DbContext + AddIdentity&lt;ZestIdentityUser&gt; + UserManager store + seed host.
    /// </summary>
    public static IdentityBuilder AddZestAspNetIdentityStore(
        this IServiceCollection services,
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions,
        Action<IdentityOptions>? configureIdentity = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(identityOptions);

        var provider = ResolveRelationalProvider(configuration, identityOptions);

        var name = string.IsNullOrWhiteSpace(identityOptions.ConnectionStringName)
            ? DefaultIdentityConnectionName
            : identityOptions.ConnectionStringName.Trim();

        var cs = configuration.GetConnectionString(name);
        if (string.IsNullOrWhiteSpace(cs))
        {
            if (provider == ZestPersistenceProvider.Sqlite
                && string.Equals(name, DefaultIdentityConnectionName, StringComparison.OrdinalIgnoreCase))
            {
                cs = DefaultIdentitySqliteConnection;
            }
            else
            {
                cs = configuration.GetConnectionString(ZestPersistenceDefaults.ConnectionName);
            }
        }

        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                $"Zest Identity connection string '{name}' is missing (Provider={provider}). " +
                $"Set ConnectionStrings:{name} (or ConnectionStrings:Zest fallback).");
        }

        if (LooksLikeMongoConnectionString(cs))
        {
            throw new InvalidOperationException(
                $"Relational Identity cannot use a Mongo connection string ('{name}'). " +
                "Set ConnectionStrings:ZestIdentity to Sqlite/Postgres, or set Zest:Auth:IdentityStore=Mongo.");
        }

        services.AddDbContext<ZestIdentityDbContext>(options =>
        {
            switch (provider)
            {
                case ZestPersistenceProvider.Sqlite:
                    options.UseSqlite(cs);
                    break;
                case ZestPersistenceProvider.PostgreSql:
                    options.UseNpgsql(cs);
                    break;
                default:
                    throw new NotSupportedException(
                        $"Unknown Zest Identity persistence provider '{provider}'.");
            }
        });
        services.AddSingleton(identityOptions);

        var builder = services.AddIdentity<ZestIdentityUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = identityOptions.RequireConfirmedAccount;
                options.Password.RequiredLength = Math.Max(6, identityOptions.PasswordRequiredLength);
                options.Password.RequireDigit = identityOptions.PasswordRequireDigit;
                options.Password.RequireLowercase = identityOptions.PasswordRequireLowercase;
                options.Password.RequireUppercase = identityOptions.PasswordRequireUppercase;
                options.Password.RequireNonAlphanumeric = identityOptions.PasswordRequireNonAlphanumeric;
                options.Lockout.AllowedForNewUsers = identityOptions.LockoutAllowedForNewUsers;
                options.Lockout.MaxFailedAccessAttempts = Math.Max(1, identityOptions.LockoutMaxFailedAccessAttempts);
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(
                    Math.Max(1, identityOptions.LockoutDefaultMinutes));
                options.User.RequireUniqueEmail = false;
                configureIdentity?.Invoke(options);
            })
            .AddEntityFrameworkStores<ZestIdentityDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IZestAdminUserStore, ZestIdentityAdminUserStore>();
        services.AddHostedService<ZestIdentityDbInitializer>();
        return builder;
    }

    /// <summary>
    /// Path B — Mongo <see cref="IZestAdminUserStore"/> (EF Identity / SignInManager yok).
    /// </summary>
    public static IServiceCollection AddZestMongoAdminUserStore(
        this IServiceCollection services,
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(identityOptions);

        var cs = ResolveMongoConnectionString(configuration, identityOptions);
        services.AddSingleton(identityOptions);
        services.AddSingleton(_ => new ZestMongoAdminUserContext(cs));
        services.AddSingleton<IPasswordHasher<MongoAdminUserDocument>, PasswordHasher<MongoAdminUserDocument>>();
        services.AddSingleton<IZestAdminUserStore, MongoZestAdminUserStore>();
        services.AddHostedService<MongoZestAdminUserInitializer>();
        return services;
    }

    /// <summary>
    /// Relational EF provider: explicit AspNetIdentity:Provider → Persistence miras → Sqlite.
    /// Persistence/explicit Mongo → Sqlite (Path A: CMS Mongo + Identity EF).
    /// Explicit Provider=MongoDb → hata (IdentityStore=Mongo kullan).
    /// </summary>
    public static ZestPersistenceProvider ResolveRelationalProvider(
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions)
    {
        if (identityOptions.Provider is { } explicitProvider)
        {
            if (explicitProvider is ZestPersistenceProvider.MongoDb)
            {
                throw new InvalidOperationException(
                    "Zest:Auth:AspNetIdentity:Provider=MongoDb is invalid for IdentityStore=Relational. " +
                    "Use Provider=Sqlite|PostgreSql, or set Zest:Auth:IdentityStore=Mongo.");
            }

            return explicitProvider;
        }

        var persistence = configuration.GetSection(ZestPersistenceOptions.SectionName)
            .Get<ZestPersistenceOptions>();
        var inherited = persistence?.Provider ?? ZestPersistenceProvider.Sqlite;
        if (inherited is ZestPersistenceProvider.MongoDb)
            return ZestPersistenceProvider.Sqlite;

        return inherited;
    }

    /// <summary>Geriye dönük alias — Relational path provider çözümlemesi.</summary>
    public static ZestPersistenceProvider ResolveProvider(
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions)
        => ResolveRelationalProvider(configuration, identityOptions);

    public static string ResolveMongoConnectionString(
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions)
    {
        var name = string.IsNullOrWhiteSpace(identityOptions.ConnectionStringName)
            ? DefaultIdentityConnectionName
            : identityOptions.ConnectionStringName.Trim();

        var cs = configuration.GetConnectionString(name);
        if (!string.IsNullOrWhiteSpace(cs) && LooksLikeMongoConnectionString(cs))
            return cs;

        var zest = configuration.GetConnectionString(ZestPersistenceDefaults.ConnectionName);
        if (!string.IsNullOrWhiteSpace(zest) && LooksLikeMongoConnectionString(zest))
            return zest;

        if (!string.IsNullOrWhiteSpace(cs) && !LooksLikeMongoConnectionString(cs))
        {
            throw new InvalidOperationException(
                $"Mongo IdentityStore requires a mongodb:// connection string. " +
                $"'{name}' is not Mongo. Set ConnectionStrings:{name} (or ConnectionStrings:Zest) to mongodb://…");
        }

        throw new InvalidOperationException(
            $"Mongo Identity connection string missing. Set ConnectionStrings:{name} or ConnectionStrings:Zest " +
            "to a mongodb:// URL (IdentityStore=Mongo).");
    }

    public static bool LooksLikeMongoConnectionString(string connectionString) =>
        connectionString.Contains("mongodb://", StringComparison.OrdinalIgnoreCase)
        || connectionString.Contains("mongodb+srv://", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Persistence connection adı — Identity fallback için (circular ref yok).</summary>
file static class ZestPersistenceDefaults
{
    public const string ConnectionName = "Zest";
}
