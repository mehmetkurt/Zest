using codeislife.Zest.Core.Installation;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Host <c>AddJsonFile</c> — optional <c>appsettings.Installation.json</c> (D2).
/// Legacy per-host <c>zest.db</c> overlay → shared <c>../../zest.shared.db</c> (rewrite + memory guard).
/// Her iki host (Admin + Public) boot’ta aynı coerce yolunu çalıştırır.
/// </summary>
public static class ZestInstallationConfigurationExtensions
{
    /// <summary>
    /// Paylaşılan DataDir altındaki overlay’i config’e ekler (optional, reloadOnChange=false).
    /// <see cref="WebApplication.CreateBuilder"/> sonrası, DI kayıtlarından önce çağır.
    /// </summary>
    public static WebApplicationBuilder AddZestInstallationOverlay(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var dataDir = builder.Configuration[$"{ZestInstallationOptions.SectionName}:DataDir"];
        var overlayName = builder.Configuration[$"{ZestInstallationOptions.SectionName}:OverlayFileName"];
        var contentRoot = builder.Environment.ContentRootPath;
        var path = ZestInstallationPaths.ResolveOverlayPathFromConfiguration(
            dataDir,
            overlayName,
            contentRoot);

        ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(path, contentRoot);
        builder.Configuration.AddJsonFile(path, optional: true, reloadOnChange: false);
        ForceSharedSqliteIfLegacy(builder.Configuration, contentRoot);
        return builder;
    }

    /// <summary>Test / generic host — <see cref="IConfigurationBuilder"/>.</summary>
    public static IConfigurationBuilder AddZestInstallationOverlay(
        this IConfigurationBuilder configuration,
        string contentRoot,
        string? dataDir = null,
        string? overlayFileName = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);

        var path = ZestInstallationPaths.ResolveOverlayPathFromConfiguration(
            dataDir,
            overlayFileName,
            contentRoot);
        ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(path, contentRoot);
        configuration.AddJsonFile(path, optional: true, reloadOnChange: false);

        // Memory guard — WebApplicationBuilder yolu ile aynı (her host).
        var built = configuration.Build();
        var overrides = BuildLegacySqliteOverride(built, contentRoot);
        if (overrides.Count > 0)
            configuration.AddInMemoryCollection(overrides);

        return configuration;
    }

    /// <summary>
    /// Sqlite CS hâlâ boş/legacy/per-host ise memory overlay ile shared zorla
    /// (rewrite başarısız veya mutlak Admin zest.db kalsa bile). Silinmeyen
    /// <c>Web.Admin/zest.db</c> dosyası boot’u kırmaz — yalnız path override.
    /// </summary>
    public static void ForceSharedSqliteIfLegacy(
        IConfigurationManager configuration,
        string? contentRoot = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var overrides = BuildLegacySqliteOverride(configuration, contentRoot);
        if (overrides.Count > 0)
            configuration.AddInMemoryCollection(overrides);
    }

    private static Dictionary<string, string?> BuildLegacySqliteOverride(
        IConfiguration configuration,
        string? contentRoot)
    {
        var provider = configuration["Zest:Persistence:Provider"];
        if (!ZestInstallationOverlayLegacyFix.IsSqliteOrDefault(provider))
            return [];

        var name = configuration["Zest:Persistence:ConnectionStringName"];
        if (string.IsNullOrWhiteSpace(name))
            name = ZestPersistenceServiceCollectionExtensions.DefaultConnectionName;

        var cs = configuration.GetConnectionString(name);
        if (!ZestSqliteConnectionString.IsLegacyPerHost(cs, contentRoot))
            return [];

        var shared = string.IsNullOrWhiteSpace(contentRoot)
            ? ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection
            : ZestSqliteConnectionString.AbsoluteSharedConnection(contentRoot);

        return new Dictionary<string, string?>
        {
            [$"ConnectionStrings:{name}"] = shared
        };
    }
}
