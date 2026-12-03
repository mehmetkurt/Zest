using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Process-içi aktif tema — stub/test. Host’ta EF store ile değiştirilir.
/// </summary>
public sealed class InMemoryActiveThemeStore : IActiveThemeStore
{
    private readonly object _gate = new();
    private string? _themeId;

    public string? GetActiveThemeId()
    {
        lock (_gate)
            return _themeId;
    }

    public void SetActiveThemeId(string themeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(themeId);
        lock (_gate)
            _themeId = themeId.Trim();
    }
}
