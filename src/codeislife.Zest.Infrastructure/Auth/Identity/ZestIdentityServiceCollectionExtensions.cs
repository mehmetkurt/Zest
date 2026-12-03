using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// Gerçek <c>AddIdentity</c> + EF SQLite store — Mode=AspNetIdentity + HostWiringComplete.
/// CookieStub varsayılan kalır; Staff≠Audience full product OUT.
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

        var name = string.IsNullOrWhiteSpace(identityOptions.ConnectionStringName)
            ? DefaultIdentityConnectionName
            : identityOptions.ConnectionStringName.Trim();

        var cs = configuration.GetConnectionString(name)
                 ?? (string.Equals(name, DefaultIdentityConnectionName, StringComparison.OrdinalIgnoreCase)
                     ? DefaultIdentitySqliteConnection
                     : configuration.GetConnectionString(ZestPersistenceDefaults.ConnectionName)
                       ?? DefaultIdentitySqliteConnection);

        services.AddDbContext<ZestIdentityDbContext>(options => options.UseSqlite(cs));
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
}

/// <summary>Persistence connection adı — Identity fallback için (circular ref yok).</summary>
file static class ZestPersistenceDefaults
{
    public const string ConnectionName = "Zest";
}
