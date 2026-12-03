namespace codeislife.Zest.Core.Recipes;

/// <summary>Recipe kök dizini + isteğe bağlı startup apply (kör değil; yapılandırma gerekir).</summary>
public sealed class ZestRecipeOptions
{
    public const string SectionName = "Zest:Recipes";

    /// <summary>Disk recipe kökü (göreli veya mutlak). Boşsa yalnızca gömülü recipe’ler.</summary>
    public string? RootPath { get; set; }

    /// <summary>Startup’ta uygulanacak recipe adları (sıralı). Boş = otomatik apply yok.</summary>
    public IList<string> ApplyOnStartup { get; set; } = [];
}
