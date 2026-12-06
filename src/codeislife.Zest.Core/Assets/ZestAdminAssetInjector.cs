namespace codeislife.Zest.Core.Assets;

/// <inheritdoc cref="IZestAdminAssetInjector" />
public sealed class ZestAdminAssetInjector(IZestAssetCatalog catalog) : IZestAdminAssetInjector
{
    /// <inheritdoc />
    public string RenderCssHtml() =>
        ZestAssetHtml.RenderCss(catalog.GetForSurfaceAsync(ZestAssetSurface.Admin).GetAwaiter().GetResult(), indent: "    ");

    /// <inheritdoc />
    public string RenderJsHtml() =>
        ZestAssetHtml.RenderJs(
            catalog.GetForSurfaceAsync(ZestAssetSurface.Admin).GetAwaiter().GetResult(),
            indent: "    ",
            moduleScript: true);

    /// <inheritdoc />
    public async Task<string> RenderCssHtmlAsync(CancellationToken cancellationToken = default)
    {
        var items = await catalog.GetForSurfaceAsync(ZestAssetSurface.Admin, cancellationToken)
            .ConfigureAwait(false);
        return ZestAssetHtml.RenderCss(items, indent: "    ");
    }

    /// <inheritdoc />
    public async Task<string> RenderJsHtmlAsync(CancellationToken cancellationToken = default)
    {
        var items = await catalog.GetForSurfaceAsync(ZestAssetSurface.Admin, cancellationToken)
            .ConfigureAwait(false);
        return ZestAssetHtml.RenderJs(items, indent: "    ", moduleScript: true);
    }
}
