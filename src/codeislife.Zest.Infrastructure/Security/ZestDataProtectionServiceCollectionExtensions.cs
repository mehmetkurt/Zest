using codeislife.Zest.Core.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Infrastructure.Security;

/// <summary>CPH-K1 — shared application name + opsiyonel key path.</summary>
public static class ZestDataProtectionServiceCollectionExtensions
{
    public static IServiceCollection AddZestDataProtection(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);

        services.Configure<ZestDataProtectionOptions>(
            configuration.GetSection(ZestDataProtectionOptions.SectionName));

        var opts = configuration.GetSection(ZestDataProtectionOptions.SectionName)
                       .Get<ZestDataProtectionOptions>()
                   ?? new ZestDataProtectionOptions();

        if (!opts.Enabled)
            return services;

        var builder = services.AddDataProtection()
            .SetApplicationName(
                string.IsNullOrWhiteSpace(opts.ApplicationName) ? "Zest" : opts.ApplicationName.Trim());

        if (!string.IsNullOrWhiteSpace(opts.KeyPath))
        {
            var path = opts.KeyPath.Trim();
            if (!Path.IsPathRooted(path))
                path = Path.GetFullPath(Path.Combine(environment.ContentRootPath, path));
            Directory.CreateDirectory(path);
            builder.PersistKeysToFileSystem(new DirectoryInfo(path));
        }

        return services;
    }
}
