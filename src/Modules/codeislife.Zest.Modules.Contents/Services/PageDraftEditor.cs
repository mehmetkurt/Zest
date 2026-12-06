using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Mapping;
using codeislife.Zest.Modules.Contents.Persistence;

namespace codeislife.Zest.Modules.Contents.Services;

/// <summary>Draft Save uygulaması — Publish çağırmaz.</summary>
public sealed class PageDraftEditor(IDynamicPageRepository repository) : IPageDraftEditor
{
    public async Task<DynamicPageDocument> CreateAsync(
        string title,
        string? slug = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = DynamicPage.Create(title, slug);
        await repository.AddAsync(page, cancellationToken).ConfigureAwait(false);
        return PageCanvasMapper.ToDocument(page);
    }

    public async Task<DynamicPageDocument> SaveDraftAsync(
        Guid pageId,
        string title,
        string slug,
        IReadOnlyList<CanvasRow> draftRows,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        var canvas = PageCanvasMapper.ToDomain(draftRows);
        page.SaveDraft(title, slug, canvas);
        await repository.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
        return PageCanvasMapper.ToDocument(page);
    }

    public async Task<DynamicPageDocument?> GetDraftAsync(
        Guid pageId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page is null ? null : PageCanvasMapper.ToDocument(page);
    }

    public async Task<DynamicPageDocument?> GetDraftBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await repository.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        return page is null ? null : PageCanvasMapper.ToDocument(page);
    }

    public async Task<IReadOnlyList<DynamicPageDocument>> ListDraftsAsync(
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var pages = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return pages.Select(p => PageCanvasMapper.ToDocument(p)).ToList();
    }

    public async Task<IReadOnlyList<PageRevisionDocument>> ListRevisionsAsync(
        Guid pageId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page.Revisions
            .OrderByDescending(r => r.Number)
            .Select(PageCanvasMapper.ToDocument)
            .ToList();
    }

    public async Task<DynamicPageDocument> RestoreRevisionAsync(
        Guid pageId,
        Guid revisionId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var page = await GetRequiredAsync(pageId, cancellationToken).ConfigureAwait(false);
        page.RestoreRevision(revisionId);
        await repository.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
        return PageCanvasMapper.ToDocument(page);
    }

    private Task EnsureSeedAsync(CancellationToken cancellationToken)
        => ContentsSeed.EnsureAsync(repository, cancellationToken);

    private async Task<DynamicPage> GetRequiredAsync(Guid pageId, CancellationToken cancellationToken)
    {
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page ?? throw new KeyNotFoundException($"Page '{pageId}' was not found.");
    }
}
