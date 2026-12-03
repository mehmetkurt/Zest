using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Theme.UstaYapi;

/// <summary>
/// Müşteri teması — gömülü <c>zest.theme.json</c>; Galvaniz atölye Public skin + FloatingContact (tel+WA).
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
