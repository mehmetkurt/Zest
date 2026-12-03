namespace codeislife.Zest.Core.Localization;

/// <summary>
/// Bilinen kültür kataloğu — kaynak dosya / marketplace runtime değil; iskelet sözleşme.
/// </summary>
public interface IZestCultureCatalog
{
    IReadOnlyList<ZestCultureInfo> Cultures { get; }

    ZestCultureInfo DefaultCulture { get; }

    ZestCultureInfo? Find(string? name);
}
