namespace codeislife.Zest.Core.Themes;

/// <summary>
/// DI’ya kayıtlı tema örneği — aktif <see cref="IZestTheme"/> ile karışmaz.
/// </summary>
public interface IZestThemeRegistration
{
    IZestTheme Theme { get; }
}

/// <summary>Somut tema kaydı sarmalayıcısı (parametreli tip — TryAddEnumerable ayırt eder).</summary>
public sealed class ZestThemeRegistration<TTheme> : IZestThemeRegistration
    where TTheme : class, IZestTheme, new()
{
    public IZestTheme Theme { get; } = new TTheme();
}
