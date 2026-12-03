using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Persistence;

namespace codeislife.Zest.Modules.Contents.Recipes;

/// <summary>Contents Feature seed kancası — recipe <c>content</c> adımı için.</summary>
public sealed class ContentsContentSeedHook(IDynamicPageRepository repository) : IContentSeedHook
{
    public Task EnsureHomeAsync(CancellationToken cancellationToken = default) =>
        ContentsSeed.EnsureAsync(repository, cancellationToken);
}
