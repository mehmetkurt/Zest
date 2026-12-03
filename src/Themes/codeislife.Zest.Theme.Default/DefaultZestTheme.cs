using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Theme.Default;

/// <summary>
/// Varsayılan tema paketi — gömülü <c>zest.theme.json</c>; Header / Content / Footer + Sidebar pane.
/// </summary>
public sealed class DefaultZestTheme : IZestTheme
{
    public DefaultZestTheme()
    {
        Manifest = ZestThemeManifestLoader.LoadFromAssembly(typeof(DefaultZestTheme).Assembly);
    }

    public ZestThemeManifest Manifest { get; }
}
