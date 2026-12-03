using codeislife.Zest.Domain.Contents;

namespace codeislife.Zest.Modules.Contents.Persistence;

/// <summary>In-memory demo sayfa — Content API <c>/api/pages/home</c> smoke.</summary>
internal static class ContentsSeed
{
    public const string HomeSlug = "home";

    public static async Task EnsureAsync(
        IDynamicPageRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetBySlugAsync(HomeSlug, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return;

        var page = DynamicPage.Create("Ana Sayfa", HomeSlug);
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget
        {
            Type = "heading",
            ConfigJson = "{\"text\":\"Zest\"}"
        });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        page.SaveDraft("Ana Sayfa", HomeSlug, canvas);
        page.Publish("seed");

        try
        {
            await repository.AddAsync(page, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış: başka çağrı seed’ledi.
        }
    }
}
