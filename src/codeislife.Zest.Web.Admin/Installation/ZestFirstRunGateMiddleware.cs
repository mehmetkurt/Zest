using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Installation;

/// <summary>
/// Interactive + not-installed → Admin’i <c>/admin/setup</c>’a yönlendirir (D1/D5).
/// Login / setup / installation API serbest; Public host’a uygulanmaz (D3).
/// </summary>
public sealed class ZestFirstRunGateMiddleware(RequestDelegate next)
{
    public const string SetupPath = "/admin/setup";

    public async Task InvokeAsync(
        HttpContext context,
        IOptions<ZestInstallationOptions> installationOptions,
        IZestInstallationState installationState)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Statik / hub dışı Admin yüzeyi
        if (!path.StartsWith("/admin", StringComparison.OrdinalIgnoreCase))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (ZestInstallationGateEvaluator.IsAllowedPath(path))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        var mode = installationOptions.Value.Mode;
        var envCompleted = ZestInstallationEnv.IsCompletedFromEnvironment();
        var markerCompleted = await installationState.IsInstalledAsync(context.RequestAborted)
            .ConfigureAwait(false);

        if (!ZestInstallationGateEvaluator.IsGateActive(mode, envCompleted, markerCompleted))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        // API → JSON 503; Razor → redirect
        if (path.StartsWith("/admin/api", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hubs", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Zest first-run gate: kurulum tamamlanmadı.",
                setup = SetupPath,
                mode = mode.ToString()
            }, context.RequestAborted).ConfigureAwait(false);
            return;
        }

        var redirect = SetupPath;
        if (!string.IsNullOrEmpty(context.Request.QueryString.Value))
        {
            // setup secret query taşınmaz; yalnız path
        }

        context.Response.Redirect(redirect);
    }
}

/// <summary>Admin pipeline — <see cref="ZestFirstRunGateMiddleware"/>.</summary>
public static class ZestFirstRunGateExtensions
{
    public static IApplicationBuilder UseZestFirstRunGate(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseMiddleware<ZestFirstRunGateMiddleware>();
    }
}
