using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// MVP stub validator — yapısal kontroller loader’da; GScan benzeri tarama sonraki faz.
/// </summary>
public sealed class PassThroughThemeActivationValidator : IThemeActivationValidator
{
    public ThemeValidationResult Validate(IZestTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        if (string.IsNullOrWhiteSpace(theme.Manifest.Id))
            return ThemeValidationResult.Fail("Tema id boş.");
        if (theme.Manifest.Zones.Count == 0)
            return ThemeValidationResult.Fail("Tema zone listesi boş.");
        return ThemeValidationResult.Ok();
    }
}
