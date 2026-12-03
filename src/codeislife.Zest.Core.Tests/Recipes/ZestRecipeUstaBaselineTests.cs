using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Recipes;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Recipes;
using codeislife.Zest.Theme.Harbor;
using codeislife.Zest.Theme.UstaYapi;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.TrustCounters;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Recipes;

public sealed class ZestRecipeUstaBaselineTests
{
    [Fact]
    public void Usta_baseline_recipe_loads_from_embedded_resource()
    {
        var catalog = new ZestRecipeCatalog();
        var recipe = catalog.GetRecipe("usta-baseline");

        Assert.NotNull(recipe);
        Assert.Equal("0.1.0", recipe.Manifest.Version);
        Assert.Equal("Usta Yapı Baseline", recipe.Manifest.DisplayName);
        Assert.Contains(recipe.Manifest.Steps, s =>
            s.Name.Equals("theme", StringComparison.OrdinalIgnoreCase)
            && s.ThemeId == "Zest.Theme.UstaYapi");
        Assert.Contains(recipe.Manifest.Steps, s =>
            s.Name.Equals("panes", StringComparison.OrdinalIgnoreCase)
            && s.Assignments is { Count: 3 });
        Assert.Contains(recipe.Manifest.Steps, s =>
            s.Name.Equals("content", StringComparison.OrdinalIgnoreCase)
            && s.Pages is { Count: 5 });

        var content = recipe.Manifest.Steps.First(s =>
            s.Name.Equals("content", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(content.Pages!, p => p.Slug == "home");
        Assert.Contains(content.Pages!, p => p.Slug == "katalog");
        Assert.Contains(content.Pages!, p => p.Slug == "urun-ornek");
        Assert.Contains(content.Pages!, p => p.Slug == "iletisim");
        Assert.Contains(content.Pages!, p => p.Slug == "kvkk");

        var home = content.Pages!.First(p => p.Slug == "home");
        Assert.Contains(home.Widgets, w => w.Type == "hero-slideshow");
        Assert.Contains(home.Widgets, w => w.Type == "category-tiles");
        Assert.Contains(home.Widgets, w => w.Type == "trust-counters");
        Assert.Contains(home.Widgets, w => w.Type == "project-gallery");
        Assert.Contains(home.Widgets, w => w.Type == "faq");
        Assert.Contains(home.Widgets, w => w.Type == "quote-form");
    }

    [Fact]
    public async Task Execute_usta_baseline_activates_theme_panes_and_pages()
    {
        await using var provider = BuildProvider();
        var executor = provider.GetRequiredService<IZestRecipeExecutor>();
        var result = await executor.ExecuteAsync("usta-baseline");

        Assert.True(result.Succeeded, string.Join("; ", result.Errors));
        Assert.Equal("Zest.Theme.UstaYapi", result.ActiveThemeId);
        Assert.True(result.HomeEnsured);
        Assert.Equal(3, result.PanesEnsured);
        Assert.Equal(5, result.PagesEnsured);

        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        Assert.Equal("Zest.Theme.UstaYapi", registry.ActiveThemeId);

        var panes = provider.GetRequiredService<IPaneRegionAssignmentStore>();
        var assignments = await panes.ListAsync();
        Assert.Contains(assignments, a => a.ZoneId == "Header");
        Assert.Contains(assignments, a => a.ZoneId == "Footer");
        Assert.Contains(assignments, a => a.ZoneId == "FloatingContact");

        var rendered = await panes.RenderAssignedZonesAsync(registry.GetActiveTheme());
        Assert.True(rendered.ContainsKey("FloatingContact"));
        Assert.Contains("data-floating-contact=\"true\"", rendered["FloatingContact"], StringComparison.Ordinal);
        Assert.Contains("zest-floating-contact__slot--tel", rendered["FloatingContact"], StringComparison.Ordinal);
        Assert.Contains("zest-floating-contact__slot--wa", rendered["FloatingContact"], StringComparison.Ordinal);

        var pages = provider.GetRequiredService<IDynamicPageRepository>();
        foreach (var slug in new[] { "home", "katalog", "urun-ornek", "iletisim", "kvkk" })
        {
            var page = await pages.GetBySlugAsync(slug);
            Assert.NotNull(page);
            Assert.NotNull(page.Live);
            Assert.True(page.Live.Rows.Count > 0);
        }

        var home = await pages.GetBySlugAsync("home");
        var types = home!.Live!.Rows[0].Cells[0].Widgets.Select(w => w.Type).ToArray();
        Assert.Contains("hero-slideshow", types);
        Assert.Contains("trust-counters", types);
        Assert.Contains("faq", types);
        Assert.Contains("quote-form", types);
    }

    [Fact]
    public async Task Execute_usta_baseline_is_idempotent_on_rerun()
    {
        await using var provider = BuildProvider();
        var executor = provider.GetRequiredService<IZestRecipeExecutor>();

        var first = await executor.ExecuteAsync("usta-baseline");
        Assert.True(first.Succeeded, string.Join("; ", first.Errors));

        var second = await executor.ExecuteAsync("usta-baseline");
        Assert.True(second.Succeeded, string.Join("; ", second.Errors));
        Assert.Equal(3, second.PanesEnsured);
        Assert.Equal(5, second.PagesEnsured);

        var panes = provider.GetRequiredService<IPaneRegionAssignmentStore>();
        var assignments = await panes.ListAsync();
        Assert.Equal(3, assignments.Count);
    }

    [Fact]
    public void Disk_usta_baseline_overrides_embedded_when_present()
    {
        var root = Path.Combine(Path.GetTempPath(), "zest-recipes-usta-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "usta-baseline.zest.json"), """
                {
                  "name": "usta-baseline",
                  "version": "9.9.9",
                  "description": "disk override",
                  "steps": [
                    { "name": "theme", "themeId": "Zest.Theme.UstaYapi" }
                  ]
                }
                """);

            var catalog = new ZestRecipeCatalog(
                Microsoft.Extensions.Options.Options.Create(new ZestRecipeOptions { RootPath = root }));
            var recipe = catalog.GetRecipe("usta-baseline");
            Assert.NotNull(recipe);
            Assert.Equal("9.9.9", recipe.Manifest.Version);
            Assert.Single(recipe.Manifest.Steps);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(
            typeof(HarborZestTheme).Assembly,
            typeof(UstaYapiZestTheme).Assembly);
        services.AddZestWidgetStrategiesFromAssemblies(
            typeof(HeroSlideshowWidgetStrategy).Assembly,
            typeof(CategoryTilesWidgetStrategy).Assembly,
            typeof(QuoteFormWidgetStrategy).Assembly,
            typeof(TrustCountersWidgetStrategy).Assembly,
            typeof(ProjectGalleryWidgetStrategy).Assembly,
            typeof(FaqWidgetStrategy).Assembly,
            typeof(TestimonialWidgetStrategy).Assembly,
            typeof(ProductGridWidgetStrategy).Assembly,
            typeof(SpecListWidgetStrategy).Assembly);
        services.AddZestRecipes();
        services.AddSingleton<IDynamicPageRepository, InMemoryDynamicPageRepository>();
        services.AddSingleton<IContentSeedHook, ContentsContentSeedHook>();
        return services.BuildServiceProvider();
    }
}
