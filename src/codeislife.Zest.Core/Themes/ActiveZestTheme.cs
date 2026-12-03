namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Aktif temaya delegasyon — <see cref="IZestThemeRegistry.SetActive"/> sonrası enjekte <see cref="IZestTheme"/> güncel kalır.
/// </summary>
public sealed class ActiveZestTheme(IZestThemeRegistry registry) : IZestTheme
{
    public ZestThemeManifest Manifest => registry.GetActiveTheme().Manifest;
}
