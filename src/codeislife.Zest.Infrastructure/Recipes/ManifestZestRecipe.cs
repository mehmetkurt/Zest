using codeislife.Zest.Core.Recipes;

namespace codeislife.Zest.Infrastructure.Recipes;

internal sealed class ManifestZestRecipe(ZestRecipeManifest manifest) : IZestRecipe
{
    public ZestRecipeManifest Manifest { get; } = manifest;
}
