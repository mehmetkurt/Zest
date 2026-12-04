using codeislife.Zest.Core.Installation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Host <c>AddJsonFile</c> — optional <c>appsettings.Installation.json</c> (D2).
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

        builder.Configuration.AddJsonFile(path, optional: true, reloadOnChange: false);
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
        return configuration.AddJsonFile(path, optional: true, reloadOnChange: false);
    }
}
