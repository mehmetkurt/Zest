namespace codeislife.Zest.Core.Recipes;

/// <summary>Keşfedilen recipe listesi — marketplace değil.</summary>
public interface IZestRecipeCatalog
{
    IReadOnlyList<IZestRecipe> Recipes { get; }

    IZestRecipe? GetRecipe(string name);
}
