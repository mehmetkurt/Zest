namespace codeislife.Zest.Core.Assets;

/// <inheritdoc cref="IZestPublicAssetInjector" />
public sealed class ZestPublicAssetInjector(IZestAssetCatalog catalog) : IZestPublicAssetInjector
{
    /// <inheritdoc />
    public string RenderCssHtml() =>
        ZestAssetHtml.RenderCss(
            catalog.GetForSurfaceAsync(ZestAssetSurface.Public).GetAwaiter().GetResult(),
            indent: "  ");

    /// <inheritdoc />
    public string RenderJsHtml() =>
        ZestAssetHtml.RenderJs(
            catalog.GetForSurfaceAsync(ZestAssetSurface.Public).GetAwaiter().GetResult(),
            indent: "  ",
            moduleScript: false);

    /// <inheritdoc />
    public async Task<string> RenderCssHtmlAsync(CancellationToken cancellationToken = default)
    {
        var items = await catalog.GetForSurfaceAsync(ZestAssetSurface.Public, cancellationToken)
            .ConfigureAwait(false);
        return ZestAssetHtml.RenderCss(items, indent: "  ");
    }

    /// <inheritdoc />
    public async Task<string> RenderJsHtmlAsync(CancellationToken cancellationToken = default)
    {
        var items = await catalog.GetForSurfaceAsync(ZestAssetSurface.Public, cancellationToken)
            .ConfigureAwait(false);
        return ZestAssetHtml.RenderJs(items, indent: "  ", moduleScript: false);
    }
}
