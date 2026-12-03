namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Kayıtlı temalar ve aktif tema erişimi — marketplace değil; host çözümü.
/// </summary>
public interface IZestThemeRegistry
{
    IReadOnlyList<IZestTheme> Themes { get; }

    IZestTheme? GetTheme(string themeId);

    IZestTheme GetActiveTheme();

    string ActiveThemeId { get; }

    /// <summary>
    /// Aktif temayı değiştirir ve <see cref="IActiveThemeStore"/>’a yazar
    /// (Admin→Public paylaşılan SQLite; restart-free). Marketplace / cookie yok.
    /// </summary>
    void SetActive(string themeId);
}
