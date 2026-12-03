using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Tema kaydı — aktif tema <see cref="IActiveThemeStore"/> üzerinden (Admin→Public; restart-free).
/// Marketplace / store UI yok.
/// </summary>
public sealed class ZestThemeRegistry : IZestThemeRegistry
{
    private readonly Dictionary<string, IZestTheme> _themes = new(StringComparer.OrdinalIgnoreCase);
    private readonly IThemeActivationValidator _validator;
    private readonly IActiveThemeStore _activeThemeStore;
    private string? _memoryActiveThemeId;

    public ZestThemeRegistry(IThemeActivationValidator validator, IActiveThemeStore activeThemeStore)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _activeThemeStore = activeThemeStore ?? throw new ArgumentNullException(nameof(activeThemeStore));
    }

    public IReadOnlyList<IZestTheme> Themes => _themes.Values.ToArray();

    public string ActiveThemeId
    {
        get
        {
            var stored = _activeThemeStore.GetActiveThemeId();
            if (!string.IsNullOrWhiteSpace(stored) && _themes.ContainsKey(stored))
                return stored;

            return _memoryActiveThemeId
                   ?? throw new InvalidOperationException("Aktif tema seçilmedi.");
        }
    }

    public IZestTheme? GetTheme(string themeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(themeId);
        return _themes.TryGetValue(themeId, out var theme) ? theme : null;
    }

    public IZestTheme GetActiveTheme()
    {
        var id = ActiveThemeId;
        return _themes.TryGetValue(id, out var theme)
            ? theme
            : throw new InvalidOperationException($"Aktif tema bulunamadı: {id}");
    }

    public void Register(IZestTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var id = theme.Manifest.Id;
        if (_themes.ContainsKey(id))
            throw new InvalidOperationException($"Tema zaten kayıtlı: {id}");

        var result = _validator.Validate(theme);
        if (!result.IsValid)
        {
            throw new InvalidOperationException(
                $"Tema doğrulama başarısız ({id}): {string.Join("; ", result.Errors)}");
        }

        _themes[id] = theme;
    }

    public void SetActive(string themeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(themeId);
        if (!_themes.ContainsKey(themeId))
            throw new InvalidOperationException($"Tema kayıtlı değil: {themeId}");

        var normalized = themeId.Trim();
        _memoryActiveThemeId = normalized;
        _activeThemeStore.SetActiveThemeId(normalized);
    }
}
