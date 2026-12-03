using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Public host — yayınlanmış <see cref="DynamicPageDocument"/> + aktif tema zone layout → HTML.
/// Draft sızdırmaz; yalnızca <see cref="DynamicPageDocument.LiveRows"/>.
/// Global pane assignment Content dışındaki zone'lara uygulanır.
/// </summary>
public interface IPublicLivePageRenderer
{
    /// <summary>
    /// Live sayfayı Header/Content/Footer (+ atanmış pane) zone’larında tam HTML belge olarak üretir.
    /// </summary>
    Task<string> RenderAsync(
        DynamicPageDocument livePage,
        IZestTheme theme,
        CancellationToken cancellationToken = default);
}
