namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Aktif Module + kayıtlı Widget <c>assets[]</c> → surface filtresi.
/// </summary>
public interface IZestAssetCatalog
{
    /// <summary>
    /// Host yüzeyine uyan asset’ler (order artan). Yalnız <see cref="ZestAssetKind.Css"/> /
    /// <see cref="ZestAssetKind.Js"/> inject adayları; image/font catalog’da kalır ama
    /// injector’lar atlar.
    /// </summary>
    Task<IReadOnlyList<ZestCatalogAsset>> GetForSurfaceAsync(
        ZestAssetSurface hostSurface,
        CancellationToken cancellationToken = default);

    /// <summary>Verilen yüzey için en az bir css/js asset var mı?</summary>
    bool HasSurface(ZestAssetSurface hostSurface);
}
