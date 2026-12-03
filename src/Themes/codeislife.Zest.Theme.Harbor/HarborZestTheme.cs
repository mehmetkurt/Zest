using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Theme.Harbor;

/// <summary>
/// Örnek ikinci tema paketi — gömülü <c>zest.theme.json</c>; Header / Content / Aside / Footer.
/// </summary>
public sealed class HarborZestTheme : IZestTheme
{
    public HarborZestTheme()
    {
        Manifest = ZestThemeManifestLoader.LoadFromAssembly(typeof(HarborZestTheme).Assembly);
    }

    public ZestThemeManifest Manifest { get; }
}
