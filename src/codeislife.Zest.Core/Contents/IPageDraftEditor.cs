using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Draft düzenleme yüzeyi — <c>Save</c> canlıyı etkilemez (Save ≠ Publish).
/// </summary>
public interface IPageDraftEditor
{
    Task<DynamicPageDocument> CreateAsync(
        string title,
        string? slug = null,
        CancellationToken cancellationToken = default);

    Task<DynamicPageDocument> SaveDraftAsync(
        Guid pageId,
        string title,
        string slug,
        IReadOnlyList<CanvasRow> draftRows,
        CancellationToken cancellationToken = default);

    Task<DynamicPageDocument?> GetDraftAsync(Guid pageId, CancellationToken cancellationToken = default);
}
