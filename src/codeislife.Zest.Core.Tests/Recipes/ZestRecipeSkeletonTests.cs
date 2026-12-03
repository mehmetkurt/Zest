using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Recipes;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Recipes;
using codeislife.Zest.Theme.Harbor;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Recipes;

public sealed class ZestRecipeSkeletonTests
{
    [Fact]
    public void Baseline_recipe_loads_from_embedded_resource()
    {
        var catalog = new ZestRecipeCatalog();
        var recipe = catalog.GetRecipe("baseline");

        Assert.NotNull(recipe);
        Assert.Equal("0.3.0", recipe.Manifest.Version);
        Assert.Contains(recipe.Manifest.Steps, s =>
            s.Name.Equals("theme", StringComparison.OrdinalIgnoreCase)
            && s.ThemeId == "Zest.Theme.Harbor");

        var content = recipe.Manifest.Steps.First(s =>
            s.Name.Equals("content", StringComparison.OrdinalIgnoreCase));
        Assert.NotNull(content.Pages);
        Assert.Contains(content.Pages, p => p.Slug == "home");
        Assert.Contains(content.Pages, p => p.Slug == "katalog");
        Assert.Contains(content.Pages, p => p.Slug == "urun-ornek");
        Assert.Contains(content.Pages, p => p.Slug == "referanslar");
        Assert.Contains(content.Pages, p => p.Slug == "icerik");
        Assert.Contains(content.Pages, p => p.Slug == "iletisim");
        Assert.Contains(content.Pages, p => p.Slug == "kvkk");

        var home = content.Pages.First(p => p.Slug == "home");
        Assert.Contains(home.Widgets, w => w.Type == "product-grid");
        Assert.Contains(home.Widgets, w => w.Type == "hero-slideshow");
        Assert.Contains(home.Widgets, w => w.Type == "testimonial");
        Assert.Contains(home.Widgets, w => w.Type == "project-gallery");

        var katalog = content.Pages.First(p => p.Slug == "katalog");
        Assert.Contains(
            katalog.Widgets.Select(w => w.ResolveConfigJson()),
            json => json.Contains("queryMode", StringComparison.OrdinalIgnoreCase)
                 && json.Contains("sirala", StringComparison.OrdinalIgnoreCase));

        var detail = content.Pages.First(p => p.Slug == "urun-ornek");
        Assert.Contains(detail.Widgets, w => w.Type == "spec-list");

        var projects = content.Pages.First(p => p.Slug == "referanslar");
        Assert.Contains(projects.Widgets, w => w.Type == "project-gallery");
        Assert.Contains(
            projects.Widgets.Select(w => w.ResolveConfigJson()),
            json => json.Contains("/projeler", StringComparison.Ordinal));

        var articles = content.Pages.First(p => p.Slug == "icerik");
        Assert.Contains(
            articles.Widgets.Select(w => w.ResolveConfigJson()),
            json => json.Contains("/yazi", StringComparison.Ordinal));

        Assert.DoesNotContain(
            content.Pages.SelectMany(p => p.Widgets).Select(w => w.ResolveConfigJson()),
            json => json.Contains("Büyükbaş", StringComparison.OrdinalIgnoreCase)
                 || json.Contains("Usta", StringComparison.OrdinalIgnoreCase));

        Assert.NotNull(catalog.GetRecipe("usta-baseline"));
    }

    [Fact]
    public async Task Execute_baseline_activates_harbor_and_seeds_catalog_pages()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(typeof(HarborZestTheme).Assembly);
        services.AddZestRecipes();
        services.AddSingleton<IDynamicPageRepository, InMemoryDynamicPageRepository>();
        services.AddSingleton<IContentSeedHook, ContentsContentSeedHook>();
        using var provider = services.BuildServiceProvider();

        var executor = provider.GetRequiredService<IZestRecipeExecutor>();
        var result = await executor.ExecuteAsync("baseline");

        Assert.True(result.Succeeded, string.Join("; ", result.Errors));
        Assert.Equal("Zest.Theme.Harbor", result.ActiveThemeId);
        Assert.True(result.HomeEnsured);
        Assert.True(result.PagesEnsured >= 7);

        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        Assert.Equal("Zest.Theme.Harbor", registry.ActiveThemeId);
        Assert.Equal("Zest.Theme.Harbor", provider.GetRequiredService<IZestTheme>().Manifest.Id);

        var pages = provider.GetRequiredService<IDynamicPageRepository>();
        var home = await pages.GetBySlugAsync("home");
        Assert.NotNull(home);
        Assert.NotNull(home.Live);
        Assert.Contains("product-grid", home.Live.Rows[0].Cells[0].Widgets.Select(w => w.Type));

        var detail = await pages.GetBySlugAsync("urun-ornek");
        Assert.NotNull(detail?.Live);
        Assert.Contains("spec-list", detail!.Live!.Rows[0].Cells[0].Widgets.Select(w => w.Type));
    }

    [Fact]
    public void Disk_recipe_root_overrides_embedded_when_present()
    {
        var root = Path.Combine(Path.GetTempPath(), "zest-recipes-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "baseline.zest.json"), """
                {
                  "name": "baseline",
                  "version": "9.9.9",
                  "description": "disk override",
                  "steps": [
                    { "name": "theme", "themeId": "Zest.Theme.Default" }
                  ]
                }
                """);

            var catalog = new ZestRecipeCatalog(
                Microsoft.Extensions.Options.Options.Create(new ZestRecipeOptions { RootPath = root }));
            var recipe = catalog.GetRecipe("baseline");
            Assert.NotNull(recipe);
            Assert.Equal("9.9.9", recipe.Manifest.Version);
            Assert.Equal("Zest.Theme.Default", recipe.Manifest.Steps[0].ThemeId);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
