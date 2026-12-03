using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Theme.UstaYapi;

/// <summary>
/// Müşteri teması — gömülü <c>zest.theme.json</c>; Header / Content / Footer + FloatingContact (tel+WA).
/// Ürün tabanı (Forge) veya generic base değil; marketplace yok.
/// </summary>
public sealed class UstaYapiZestTheme : IZestTheme
{
    public UstaYapiZestTheme()
    {
        Manifest = ZestThemeManifestLoader.LoadFromAssembly(typeof(UstaYapiZestTheme).Assembly);
    }

    public ZestThemeManifest Manifest { get; }
}
