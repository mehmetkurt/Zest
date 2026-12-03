using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Recipes;

/// <summary>
/// Recipe adımlarını uygular — tema + pane assignment + content canvas seed.
/// Kör auto-apply yok (<c>ApplyOnStartup</c> boşken hosted service no-op).
/// </summary>
public sealed class ZestRecipeExecutor(
    IZestRecipeCatalog catalog,
    IZestThemeRegistry themes,
    IPaneRegionAssignmentStore? panes = null,
    IContentSeedHook? contentSeed = null) : IZestRecipeExecutor
{
    public async Task<ZestRecipeExecutionResult> ExecuteAsync(
        string recipeName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipeName);

        var recipe = catalog.GetRecipe(recipeName);
        if (recipe is null)
        {
            return new ZestRecipeExecutionResult
            {
                RecipeName = recipeName,
                Succeeded = false,
                Errors = [$"Recipe bulunamadı: {recipeName}"]
            };
        }

        var messages = new List<string>();
        var errors = new List<string>();
        var homeEnsured = false;
        var panesEnsured = 0;
        var pagesEnsured = 0;

        foreach (var step in recipe.Manifest.Steps)
        {
            var kind = step.Name.Trim();
            if (kind.Equals("theme", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    themes.SetActive(step.ThemeId!);
                    messages.Add($"Aktif tema: {step.ThemeId}");
                }
                catch (Exception ex)
                {
                    errors.Add($"Tema aktivasyonu başarısız ({step.ThemeId}): {ex.Message}");
                }

                continue;
            }

            if (kind.Equals("panes", StringComparison.OrdinalIgnoreCase))
            {
                if (panes is null)
                {
                    errors.Add("panes adımı: IPaneRegionAssignmentStore yok");
                    continue;
                }

                if (step.Assignments is null || step.Assignments.Count == 0)
                {
                    messages.Add("panes adımı: assignments boş — atlandı");
                    continue;
                }

                foreach (var assignment in step.Assignments)
                {
                    try
                    {
                        await ReplaceZoneAssignmentsAsync(assignment, cancellationToken)
                            .ConfigureAwait(false);
                        panesEnsured++;
                        messages.Add(
                            $"panes: {assignment.ZoneId} ← {assignment.WidgetType}");
                    }
                    catch (Exception ex)
                    {
                        errors.Add(
                            $"Pane ataması başarısız ({assignment.ZoneId}/{assignment.WidgetType}): {ex.Message}");
                    }
                }

                continue;
            }

            if (kind.Equals("content", StringComparison.OrdinalIgnoreCase))
            {
                if (contentSeed is null)
                {
                    messages.Add("content adımı: IContentSeedHook yok — seed atlandı");
                    continue;
                }

                if (step.EnsureHome && (step.Pages is null || step.Pages.Count == 0))
                {
                    try
                    {
                        await contentSeed.EnsureHomeAsync(cancellationToken).ConfigureAwait(false);
                        homeEnsured = true;
                        pagesEnsured++;
                        messages.Add("content adımı: home seed uygulandı");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Home seed başarısız: {ex.Message}");
                    }
                }

                if (step.Pages is { Count: > 0 })
                {
                    foreach (var page in step.Pages)
                    {
                        try
                        {
                            await contentSeed.EnsurePageAsync(page, cancellationToken)
                                .ConfigureAwait(false);
                            pagesEnsured++;
                            if (string.Equals(page.Slug, "home", StringComparison.OrdinalIgnoreCase))
                                homeEnsured = true;
                            messages.Add($"content: sayfa seed '{page.Slug}'");
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Sayfa seed başarısız ({page.Slug}): {ex.Message}");
                        }
                    }
                }
                else if (!step.EnsureHome)
                {
                    messages.Add("content adımı: ensureHome=false ve pages yok — atlandı");
                }

                continue;
            }

            errors.Add($"Bilinmeyen recipe adımı: {step.Name}");
        }

        return new ZestRecipeExecutionResult
        {
            RecipeName = recipe.Manifest.Name,
            Succeeded = errors.Count == 0,
            ActiveThemeId = themes.ActiveThemeId,
            HomeEnsured = homeEnsured,
            PanesEnsured = panesEnsured,
            PagesEnsured = pagesEnsured,
            Messages = messages,
            Errors = errors
        };
    }

    private async Task ReplaceZoneAssignmentsAsync(
        ZestRecipePaneAssignment assignment,
        CancellationToken cancellationToken)
    {
        var existing = await panes!
            .ListByZoneAsync(assignment.ZoneId, cancellationToken)
            .ConfigureAwait(false);
        foreach (var item in existing)
            await panes.RemoveAsync(item.Id, cancellationToken).ConfigureAwait(false);

        await panes.AssignAsync(
                new PaneAssignmentInput
                {
                    ZoneId = assignment.ZoneId,
                    WidgetType = assignment.WidgetType,
                    ConfigJson = assignment.ConfigJson,
                    SortOrder = assignment.SortOrder
                },
                cancellationToken)
            .ConfigureAwait(false);
    }
}
