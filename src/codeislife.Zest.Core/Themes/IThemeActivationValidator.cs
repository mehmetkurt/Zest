namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Tema aktivasyon öncesi doğrulama (Ghost GScan ruhu) — MVP’de stub.
/// </summary>
public interface IThemeActivationValidator
{
    ThemeValidationResult Validate(IZestTheme theme);
}

/// <summary>Tema doğrulama sonucu.</summary>
public sealed record ThemeValidationResult(bool IsValid, IReadOnlyList<string> Errors)
{
    public static ThemeValidationResult Ok() => new(true, []);

    public static ThemeValidationResult Fail(params string[] errors) => new(false, errors);
}
