using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Public host — yayınlanmış <see cref="DynamicPageDocument"/> + aktif tema zone layout → HTML.
/// Draft sızdırmaz; yalnızca <see cref="DynamicPageDocument.LiveRows"/>.
/// </summary>
public interface IPublicLivePageRenderer
{
    /// <summary>
    /// Live sayfayı Header/Content/Footer zone’larında tam HTML belge olarak üretir.
    /// </summary>
    string Render(DynamicPageDocument livePage, IZestTheme theme);
}
