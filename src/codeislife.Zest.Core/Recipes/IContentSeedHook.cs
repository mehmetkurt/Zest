namespace codeislife.Zest.Core.Recipes;

/// <summary>
/// Recipe <c>content</c> adımı için host/Feature seed kancası — Core → Modules bağımlılığı yok.
/// </summary>
public interface IContentSeedHook
{
    Task EnsureHomeAsync(CancellationToken cancellationToken = default);
}
