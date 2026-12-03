using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Recipes;

/// <summary>
/// Recipe adımlarını uygular — tema aktivasyonu + opsiyonel content seed.
/// </summary>
public sealed class ZestRecipeExecutor(
    IZestRecipeCatalog catalog,
    IZestThemeRegistry themes,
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

            if (kind.Equals("content", StringComparison.OrdinalIgnoreCase))
            {
                if (!step.EnsureHome)
                {
                    messages.Add("content adımı: ensureHome=false — atlandı");
                    continue;
                }

                if (contentSeed is null)
                {
                    messages.Add("content adımı: IContentSeedHook yok — home seed atlandı");
                    continue;
                }

                try
                {
                    await contentSeed.EnsureHomeAsync(cancellationToken).ConfigureAwait(false);
                    homeEnsured = true;
                    messages.Add("content adımı: home seed uygulandı");
                }
                catch (Exception ex)
                {
                    errors.Add($"Home seed başarısız: {ex.Message}");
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
            Messages = messages,
            Errors = errors
        };
    }
}
