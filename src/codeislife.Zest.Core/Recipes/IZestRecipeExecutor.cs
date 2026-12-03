namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// Recipe çalıştırıcı — tema aktivasyonu + pane/content seed; kör auto-apply yok.
/// </summary>
public interface IZestRecipeExecutor
{
    Task<ZestRecipeExecutionResult> ExecuteAsync(
        string recipeName,
        CancellationToken cancellationToken = default);
}

/// <summary>Recipe çalıştırma özeti.</summary>
public sealed class ZestRecipeExecutionResult
{
    public required string RecipeName { get; init; }

    public required bool Succeeded { get; init; }

    public string? ActiveThemeId { get; init; }

    public bool HomeEnsured { get; init; }

    public int PanesEnsured { get; init; }

    public int PagesEnsured { get; init; }

    public IReadOnlyList<string> Messages { get; init; } = [];

    public IReadOnlyList<string> Errors { get; init; } = [];
}
