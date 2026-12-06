using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Host SWA wiring — <see cref="StaticAssetsEndpointRouteBuilderExtensions.MapStaticAssets"/> +
/// Public admin surface sızıntı engeli.
/// </summary>
public static class ZestStaticWebAssetHostingExtensions
{
    /// <summary>
    /// Public host: <c>/_content/…/admin/…</c> isteklerini 404 ile keser (P5 surface).
    /// Admin host’ta çağırma.
    /// </summary>
    public static IApplicationBuilder UseZestPublicAdminAssetBlock(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.Use(async (context, next) =>
        {
            if (ZestStaticWebAssetPaths.IsAdminSurfaceContentPath(context.Request.Path.Value))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            await next().ConfigureAwait(false);
        });
    }

    /// <summary>
    /// RCL / build Static Web Assets endpoint’lerini haritalar (P2).
    /// Host <c>wwwroot</c> için mevcut <c>UseStaticFiles</c> yanında kullanılır.
    /// </summary>
    public static IEndpointConventionBuilder MapZestStaticAssets(
        this IEndpointRouteBuilder endpoints,
        string? staticAssetsManifestPath = null)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        return endpoints.MapStaticAssets(staticAssetsManifestPath);
    }
}
