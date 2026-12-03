namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Aktif tema kimliği kalıcılığı — Admin/Public ayrı process; bellek yetmez.
/// Marketplace yok; cookie değil (site geneli).
/// </summary>
public interface IActiveThemeStore
{
    /// <summary>Kayıtlı aktif tema id; yoksa <c>null</c>.</summary>
    string? GetActiveThemeId();

    /// <summary>Aktif tema id yazar (upsert).</summary>
    void SetActiveThemeId(string themeId);
}
