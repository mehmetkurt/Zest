using codeislife.Zest.Core.Installation;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Host <c>AddJsonFile</c> — optional <c>appsettings.Installation.json</c> (D2).
/// Legacy per-host <c>zest.db</c> overlay → shared <c>../../zest.shared.db</c> (rewrite + memory guard).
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
        var path = ZestInstallationPaths.ResolveOverlayPathFromConfiguration(
            dataDir,
            overlayName,
            builder.Environment.ContentRootPath);

        ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(path);
        builder.Configuration.AddJsonFile(path, optional: true, reloadOnChange: false);
        ForceSharedSqliteIfLegacy(builder.Configuration);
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
        ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(path);
        // Disk rewrite yeterli; WebApplicationBuilder yolu ayrıca memory guard ekler.
        return configuration.AddJsonFile(path, optional: true, reloadOnChange: false);
    }

    /// <summary>
    /// Sqlite CS hâlâ boş/legacy ise memory overlay ile shared default zorla (rewrite başarısız olsa bile).
    /// </summary>
    public static void ForceSharedSqliteIfLegacy(IConfigurationManager configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var overrides = BuildLegacySqliteOverride(configuration);
        if (overrides.Count > 0)
            configuration.AddInMemoryCollection(overrides);
    }

    private static Dictionary<string, string?> BuildLegacySqliteOverride(IConfiguration configuration)
    {
        var provider = configuration["Zest:Persistence:Provider"];
        if (!ZestInstallationOverlayLegacyFix.IsSqliteOrDefault(provider))
            return [];

        var name = configuration["Zest:Persistence:ConnectionStringName"];
        if (string.IsNullOrWhiteSpace(name))
            name = ZestPersistenceServiceCollectionExtensions.DefaultConnectionName;

        var cs = configuration.GetConnectionString(name);
        if (!ZestSqliteConnectionString.IsLegacyPerHost(cs))
            return [];

        return new Dictionary<string, string?>
        {
            [$"ConnectionStrings:{name}"] =
                ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection
        };
    }
}
