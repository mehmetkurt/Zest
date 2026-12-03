using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Live canvas gövdesi (Row/Cell/Widget) → HTML fragment.
/// Public Content zone; draft satırları kabul edilmez (çağıran live vermeli).
/// </summary>
public interface ICanvasHtmlRenderer
{
    /// <summary>Yayınlanmış canvas satırlarını HTML’e çevirir (widget marketplace yok).</summary>
    string RenderBody(IReadOnlyList<CanvasRow> liveRows);
}
