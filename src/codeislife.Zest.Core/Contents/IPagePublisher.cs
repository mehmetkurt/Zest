using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Contents;

/// <summary>
/// Yayın yüzeyi — draft’ı live’a yükseltir; Save ile karıştırılmaz.
/// Publish/Unpublish Admin API; live okuma Content API.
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

    /// <summary>Content API — slug ile yalnızca yayınlanmış gövde; draft satırları yok.</summary>
    Task<DynamicPageDocument?> GetLiveBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Yalnızca yayınlanmış (live) sayfalar — sitemap / SEO listeleri; draft yok.</summary>
    Task<IReadOnlyList<DynamicPageDocument>> ListLiveAsync(CancellationToken cancellationToken = default);
}
