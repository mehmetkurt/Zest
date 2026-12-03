using System.Reflection;
using codeislife.Zest.Core.Recipes;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Recipes;

/// <summary>
/// Gömülü + disk recipe kataloğu — store/marketplace yok.
/// </summary>
public sealed class ZestRecipeCatalog : IZestRecipeCatalog
{
    private readonly Dictionary<string, IZestRecipe> _recipes;

    public ZestRecipeCatalog(
        IOptions<ZestRecipeOptions>? options = null,
        Assembly? embeddedAssembly = null)
    {
        _recipes = new Dictionary<string, IZestRecipe>(StringComparer.OrdinalIgnoreCase);

        var assembly = embeddedAssembly ?? typeof(ZestRecipeCatalog).Assembly;
        foreach (var manifest in ZestRecipeManifestLoader.LoadAllFromAssembly(assembly))
            Upsert(manifest);

        var root = options?.Value.RootPath;
        if (!string.IsNullOrWhiteSpace(root))
        {
            var full = Path.GetFullPath(root);
            if (Directory.Exists(full))
            {
                foreach (var file in Directory.EnumerateFiles(full, "*" + ZestRecipeManifestLoader.FileSuffix)
                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    Upsert(ZestRecipeManifestLoader.LoadFromFile(file));
                }
            }
        }
    }

    public IReadOnlyList<IZestRecipe> Recipes => _recipes.Values.ToArray();

    public IZestRecipe? GetRecipe(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return _recipes.TryGetValue(name, out var recipe) ? recipe : null;
    }

    private void Upsert(ZestRecipeManifest manifest) =>
        _recipes[manifest.Name] = new ManifestZestRecipe(manifest);
}
