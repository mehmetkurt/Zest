using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Draft düzenleme yüzeyi — <c>Save</c> canlıyı etkilemez (Save ≠ Publish).
/// Admin API’ye aittir; Content API bu sözleşmeyi kullanmaz.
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

    /// <summary>
    /// Slug ile draft — Public Studio köprüsü (ID drift / ayrı DB seed 404’sünü önler).
    /// </summary>
    Task<DynamicPageDocument?> GetDraftBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Admin liste — draft + durum meta; live Content API değil.</summary>
    Task<IReadOnlyList<DynamicPageDocument>> ListDraftsAsync(CancellationToken cancellationToken = default);

    /// <summary>Yayın revision geçmişi (meta + snapshot satırları); Publish çağırmaz.</summary>
    Task<IReadOnlyList<PageRevisionDocument>> ListRevisionsAsync(
        Guid pageId,
        CancellationToken cancellationToken = default);

    /// <summary>Revision’ı draft’a yükler — Live’ı değiştirmez (Restore ≠ Publish).</summary>
    Task<DynamicPageDocument> RestoreRevisionAsync(
        Guid pageId,
        Guid revisionId,
        CancellationToken cancellationToken = default);
}
