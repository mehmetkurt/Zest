namespace codeislife.Zest.Core.Localization;

/// <summary>
/// İstek kapsamındaki aktif kültür — UI ve içerik kültürleri ayrı okunur.
/// </summary>
public interface IZestCultureContext
{
    /// <summary>Çözülmüş birleşik kültür (çoğu durumda UI = content stub).</summary>
    ZestCultureInfo Current { get; }

    /// <summary>Shell / Admin UI kültürü.</summary>
    string UiCultureName { get; }

    /// <summary>İçerik yerelleştirme kültürü (association / culture satırı anahtarı).</summary>
    string ContentCultureName { get; }
}
