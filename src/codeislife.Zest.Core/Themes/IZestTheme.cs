namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Tema sözleşmesi — canvas gövde Content zone'da; pane/region yan ürün.
/// Temada EF / Admin API / iş mantığı yok.
/// </summary>
public interface IZestTheme
{
    ZestThemeManifest Manifest { get; }
}
