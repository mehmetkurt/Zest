using codeislife.Zest.Core.Observability;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Observability;

/// <summary>Her istekte releaseId/slot log scope (CPH-O1).</summary>
public sealed class ZestReleaseLogScopeMiddleware(
    RequestDelegate next,
    IOptions<ZestObservabilityOptions> options,
    ILogger<ZestReleaseLogScopeMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var opts = options.Value;
        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["zest.releaseId"] = string.IsNullOrWhiteSpace(opts.ReleaseId) ? "dev" : opts.ReleaseId,
            ["zest.slot"] = string.IsNullOrWhiteSpace(opts.Slot) ? "default" : opts.Slot
        }))
        {
            await next(context).ConfigureAwait(false);
        }
    }
}

public static class ZestReleaseLogScopeExtensions
{
    public static IApplicationBuilder UseZestReleaseLogScope(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseMiddleware<ZestReleaseLogScopeMiddleware>();
    }

    public static IServiceCollection AddZestObservability(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        services.Configure<ZestObservabilityOptions>(
            configuration.GetSection(ZestObservabilityOptions.SectionName));
        services.Configure<ZestReleaseMetricGateOptions>(
            configuration.GetSection(ZestReleaseMetricGateOptions.SectionName));
        services.TryAddSingleton<IZestReleaseMetricGate, ZestReleaseMetricGateEvaluator>();
        return services;
    }
}
