namespace codeislife.Zest.Core.Assets;

/// <summary>Surface filtre yardımcıları — catalog / inject fazları için.</summary>
public static class ZestAssetSurfaces
{
    /// <summary>
    /// Asset’in verilen host yüzeyinde yüklenip yüklenmeyeceğini döner.
    /// <see cref="ZestAssetSurface.Both"/> her iki host’a uyar.
    /// </summary>
    public static bool Matches(ZestAssetSurface assetSurface, ZestAssetSurface hostSurface)
    {
        if (hostSurface == ZestAssetSurface.Both)
            return true;
        return assetSurface == ZestAssetSurface.Both || assetSurface == hostSurface;
    }
}
