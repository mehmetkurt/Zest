namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// Recipe <c>content</c> adımı için host/Feature seed kancası — Core → Modules bağımlılığı yok.
/// </summary>
public interface IContentSeedHook
{
    /// <summary>Minimal home seed (baseline geriye uyum).</summary>
    Task EnsureHomeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Canvas stub sayfa upsert + publish. Var olan slug güncellenir (manuel recipe re-run).
    /// </summary>
    Task EnsurePageAsync(
        ZestRecipePageSeed page,
        CancellationToken cancellationToken = default);
}
