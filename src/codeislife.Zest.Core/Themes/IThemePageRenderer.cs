using codeislife.Zest.Core.Seo;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Public host tema sayfa render’ı — zone HTML’lerini layout’a yerleştirir.
/// </summary>
public interface IThemePageRenderer
{
    /// <summary>
    /// Aktif temanın zone sırasına göre HTML belge üretir; asset’leri head’e bağlar.
    /// </summary>
    /// <param name="documentTitle">İsteğe bağlı sayfa başlığı (<c>&lt;title&gt;</c>); yoksa tema adı.</param>
    /// <param name="seo">Open Graph / Twitter / canonical meta; yoksa yalnızca title + generator.</param>
    string Render(
        IZestTheme theme,
        IReadOnlyDictionary<string, string> zoneHtml,
        string? documentTitle = null,
        ZestSeoMeta? seo = null);
}
