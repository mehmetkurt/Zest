using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Persistence;

namespace codeislife.Zest.Modules.Contents.Recipes;

/// <summary>Contents Feature seed kancası — recipe <c>content</c> adımı için.</summary>
public sealed class ContentsContentSeedHook(IDynamicPageRepository repository) : IContentSeedHook
{
    public Task EnsureHomeAsync(CancellationToken cancellationToken = default) =>
        ContentsSeed.EnsureAsync(repository, cancellationToken);

    public async Task EnsurePageAsync(
        ZestRecipePageSeed page,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentException.ThrowIfNullOrWhiteSpace(page.Slug);
        ArgumentException.ThrowIfNullOrWhiteSpace(page.Title);

        var canvas = BuildCanvas(page.Widgets);
        var slug = page.Slug.Trim();
        var title = page.Title.Trim();
        var existing = await repository.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            var created = DynamicPage.Create(title, slug);
            created.SaveDraft(title, slug, canvas);
            created.Publish("recipe-seed");
            try
            {
                await repository.AddAsync(created, cancellationToken).ConfigureAwait(false);
            }
            catch (InvalidOperationException)
            {
                // Yarış: başka çağrı seed’ledi — yeniden oku ve güncelle.
                existing = await repository.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
                if (existing is null)
                    throw;
                existing.SaveDraft(title, slug, canvas);
                existing.Publish("recipe-seed");
                await repository.UpdateAsync(existing, cancellationToken).ConfigureAwait(false);
            }

            return;
        }

        existing.SaveDraft(title, slug, canvas);
        existing.Publish("recipe-seed");
        await repository.UpdateAsync(existing, cancellationToken).ConfigureAwait(false);
    }

    private static PageCanvas BuildCanvas(IReadOnlyList<ZestRecipeWidgetSeed> widgets)
    {
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };

        if (widgets.Count == 0)
        {
            cell.Widgets.Add(new PageWidget
            {
                Type = "heading",
                ConfigJson = "{\"text\":\"Zest\"}"
            });
        }
        else
        {
            foreach (var widget in widgets)
            {
                cell.Widgets.Add(new PageWidget
                {
                    Type = widget.Type.Trim(),
                    ConfigJson = widget.ResolveConfigJson()
                });
            }
        }

        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        return canvas;
    }
}
