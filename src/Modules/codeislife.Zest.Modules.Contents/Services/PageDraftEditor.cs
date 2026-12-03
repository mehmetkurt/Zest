using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Mapping;

namespace codeislife.Zest.Modules.Contents.Services;

/// <summary>Draft Save uygulaması — Publish çağırmaz.</summary>
public sealed class PageDraftEditor(IDynamicPageRepository repository) : IPageDraftEditor
{
    public async Task<DynamicPageDocument> CreateAsync(
        string title,
        string? slug = null,
        CancellationToken cancellationToken = default)
    {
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
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page is null ? null : PageCanvasMapper.ToDocument(page);
    }

    private async Task<DynamicPage> GetRequiredAsync(Guid pageId, CancellationToken cancellationToken)
    {
        var page = await repository.GetByIdAsync(pageId, cancellationToken).ConfigureAwait(false);
        return page ?? throw new KeyNotFoundException($"Page '{pageId}' was not found.");
    }
}
