using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// Gerçek <c>AddIdentity</c> + EF store (Sqlite veya PostgreSQL) — Mode=AspNetIdentity + HostWiringComplete.
/// CookieStub varsayılan kalır; Staff≠Audience full product OUT; Mongo Identity OUT.
/// </summary>
public static class ZestIdentityServiceCollectionExtensions
{
    public const string DefaultIdentityConnectionName = "ZestIdentity";
    public const string DefaultIdentitySqliteConnection = "Data Source=zest-identity.db";

    /// <summary>
    /// Identity DbContext + AddIdentity&lt;ZestIdentityUser&gt; + UserManager store + seed host.
    /// Çağıran taraf cookie scheme / capability policy’yi ayrı kurar.
    /// </summary>
    public static IdentityBuilder AddZestAspNetIdentityStore(
        this IServiceCollection services,
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions,
        Action<IdentityOptions>? configureIdentity = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(identityOptions);

        var provider = ResolveProvider(configuration, identityOptions);
        if (provider is ZestPersistenceProvider.MongoDb)
        {
            throw new NotSupportedException(
                "Zest AspNetIdentity does not support Provider=MongoDb (Phase 9 item 7). " +
                "Use Sqlite or PostgreSql for Identity, or keep CMS on Mongo with relational Identity.");
        }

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
    /// Identity provider: <c>AspNetIdentity:Provider</c> → else <c>Zest:Persistence:Provider</c> → Sqlite.
    /// </summary>
    public static ZestPersistenceProvider ResolveProvider(
        IConfiguration configuration,
        ZestAspNetIdentityOptions identityOptions)
    {
        if (identityOptions.Provider is { } explicitProvider)
            return explicitProvider;

        var persistence = configuration.GetSection(ZestPersistenceOptions.SectionName)
            .Get<ZestPersistenceOptions>();
        return persistence?.Provider ?? ZestPersistenceProvider.Sqlite;
    }
}

/// <summary>Persistence connection adı — Identity fallback için (circular ref yok).</summary>
file static class ZestPersistenceDefaults
{
    public const string ConnectionName = "Zest";
}
