using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Mapping;
using codeislife.Zest.Modules.Contents.Persistence;

namespace codeislife.Zest.Modules.Contents.Services;

/// <summary>Publish / Unpublish / Archive — SaveDraft ile karışmaz.</summary>
public sealed class PagePublisher(IDynamicPageRepository repository) : IPagePublisher
{
    public async Task<PageRevisionDocument> PublishAsync(
        Guid pageId,
        string? note = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        var revision = page.Publish(note);
        await repository.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
        return PageCanvasMapper.ToDocument(revision);
    }

    public async Task UnpublishAsync(Guid pageId, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        page.Unpublish();
        await repository.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
    }

    public async Task ArchiveAsync(Guid pageId, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        page.Archive();
        await repository.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
    }

    public async Task<DynamicPageDocument?> GetLiveAsync(
        Guid pageId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return ToLiveOnlyDocument(page);
    }

    public async Task<DynamicPageDocument?> GetLiveBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await repository.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        return ToLiveOnlyDocument(page);
    }

    public async Task<IReadOnlyList<DynamicPageDocument>> ListLiveAsync(
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var pages = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return pages
            .Select(ToLiveOnlyDocument)
            .Where(doc => doc is not null)
            .Cast<DynamicPageDocument>()
            .ToList();
    }

    /// <summary>Content yüzeyi — draft satırları asla sızmaz.</summary>
    private static DynamicPageDocument? ToLiveOnlyDocument(DynamicPage? page)
    {
        if (page is null || page.Status != PagePublicationStatus.Published || page.Live is null)
            return null;

        var liveRows = PageCanvasMapper.ToDocument(page.Live);
        return new DynamicPageDocument
        {
            Id = page.Id,
            Title = page.Title,
            Slug = page.Slug,
            Status = page.Status,
            HasUnpublishedChanges = false,
            DraftRows = [],
            LiveRows = liveRows,
            LatestRevisionNumber = page.LatestRevisionNumber,
            CreatedAtUtc = page.CreatedAtUtc,
            UpdatedAtUtc = page.UpdatedAtUtc,
            PublishedAtUtc = page.PublishedAtUtc
        };
    }

    private Task EnsureSeedAsync(CancellationToken cancellationToken)
        => ContentsSeed.EnsureAsync(repository, cancellationToken);

    private async Task<DynamicPage> GetRequiredAsync(Guid pageId, CancellationToken cancellationToken)
    {
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page ?? throw new KeyNotFoundException($"Page '{pageId}' was not found.");
    }
}
