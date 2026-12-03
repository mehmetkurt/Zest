using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Yayın yüzeyi — draft’ı live’a yükseltir; Save ile karıştırılmaz.
/// </summary>
public interface IPagePublisher
{
    Task<PageRevisionDocument> PublishAsync(
        Guid pageId,
        string? note = null,
        CancellationToken cancellationToken = default);

    Task UnpublishAsync(Guid pageId, CancellationToken cancellationToken = default);

    Task ArchiveAsync(Guid pageId, CancellationToken cancellationToken = default);

    /// <summary>Yalnızca yayınlanmış (live) gövde; draft değil.</summary>
    Task<DynamicPageDocument?> GetLiveAsync(Guid pageId, CancellationToken cancellationToken = default);
}
