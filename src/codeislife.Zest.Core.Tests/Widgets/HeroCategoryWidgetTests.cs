using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Widget.Callout;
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

namespace codeislife.Zest.Core.Tests.Widgets;

/// <summary>hero-slideshow + category-tiles paketleri.</summary>
public sealed class HeroCategoryWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_hero_and_category_tiles()
    {
        var hero = ZestWidgetManifestLoader.LoadFromAssembly(typeof(HeroSlideshowWidgetStrategy).Assembly);
        Assert.Equal("hero-slideshow", hero.Id);
        Assert.Equal("Hero", hero.Label);
        Assert.Equal("0.1.0", hero.Version);
        Assert.Contains(hero.Fields, f => f.Key == "ctaPrimaryLabel");
        Assert.Contains(hero.Fields, f => f.Key == "headline");

        var tiles = ZestWidgetManifestLoader.LoadFromAssembly(typeof(CategoryTilesWidgetStrategy).Assembly);
        Assert.Equal("category-tiles", tiles.Id);
        Assert.Equal("Kategori karoları", tiles.Label);
        Assert.Contains(tiles.Fields, f => f.Key == "tilesJson");
    }

    [Fact]
    public void Registry_includes_hero_and_category_tiles()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("hero-slideshow"));
        Assert.NotNull(registry.GetStrategy("category-tiles"));
        Assert.Contains("hero-slideshow", registry.Types);
        Assert.Contains("category-tiles", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Hero_always_renders_required_primary_cta()
    {
        var strategy = new HeroSlideshowWidgetStrategy();

        var withCta = strategy.RenderHtml(
            """{"eyebrow":"Marka","headline":"Başlık","support":"Destek","ctaPrimaryLabel":"Teklif Al","ctaPrimaryHref":"/teklif"}""");
        Assert.Contains("zest-widget-hero", withCta, StringComparison.Ordinal);
        Assert.Contains("data-hero=\"full-bleed\"", withCta, StringComparison.Ordinal);
        Assert.Contains("zest-widget-hero__cta--primary", withCta, StringComparison.Ordinal);
        Assert.Contains("href=\"/teklif\"", withCta, StringComparison.Ordinal);
        Assert.Contains(">Teklif Al</a>", withCta, StringComparison.Ordinal);

        var missingCta = strategy.RenderHtml("""{"headline":"Yalnız başlık"}""");
        Assert.Contains("zest-widget-hero__cta--primary", missingCta, StringComparison.Ordinal);
        Assert.Contains(">Teklif Al</a>", missingCta, StringComparison.Ordinal);
        Assert.Contains("href=\"/teklif\"", missingCta, StringComparison.Ordinal);
    }

    [Fact]
    public void Hero_encodes_html_and_secondary_cta()
    {
        var strategy = new HeroSlideshowWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"headline":"<b>x</b>","ctaPrimaryLabel":"A&B","ctaSecondaryLabel":"İncele","ctaSecondaryHref":"/urunler"}""");

        Assert.DoesNotContain("<b>x</b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-hero__cta--secondary", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Hero_image_includes_dimensions_and_lcp_hints()
    {
        var strategy = new HeroSlideshowWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"headline":"H","src":"/m.jpg","alt":"Atölye"}""");

        Assert.Contains("width=\"1600\"", html, StringComparison.Ordinal);
        Assert.Contains("height=\"900\"", html, StringComparison.Ordinal);
        Assert.Contains("loading=\"eager\"", html, StringComparison.Ordinal);
        Assert.Contains("fetchpriority=\"high\"", html, StringComparison.Ordinal);
        Assert.Contains("decoding=\"async\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Category_tiles_defaults_to_buyukbas_kucukbas()
    {
        var strategy = new CategoryTilesWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-category-tiles", html, StringComparison.Ordinal);
        Assert.Contains(">Büyükbaş</span>", html, StringComparison.Ordinal);
        Assert.Contains(">Küçükbaş</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler/buyukbas\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler/kucukbas\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Category_tiles_parses_tiles_json_and_encodes()
    {
        var strategy = new CategoryTilesWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Seç","tilesJson":"[{\"title\":\"<Suluk>\",\"href\":\"/s\",\"imageSrc\":\"\",\"imageAlt\":\"a\"}]"}""");

        Assert.Contains(">Seç</h2>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;Suluk&gt;", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<Suluk>", html, StringComparison.Ordinal);
        Assert.DoesNotContain(">Büyükbaş</span>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_renders_hero_and_category_tiles()
    {
        using var provider = BuildProvider();
        var canvas = provider.GetRequiredService<ICanvasHtmlRenderer>();

        var html = canvas.RenderBody(
        [
            new CanvasRow
            {
                Cells =
                [
                    new CanvasCell
                    {
                        Widgets =
                        [
                            new CanvasWidget
                            {
                                Type = "hero-slideshow",
                                ConfigJson = "{\"headline\":\"Hero\",\"ctaPrimaryLabel\":\"Teklif Al\",\"ctaPrimaryHref\":\"/teklif\"}"
                            },
                            new CanvasWidget
                            {
                                Type = "category-tiles",
                                ConfigJson = "{\"heading\":\"Kategoriler\"}"
                            }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"hero-slideshow\"", html, StringComparison.Ordinal);
        Assert.Contains("data-widget-type=\"category-tiles\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-hero", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-category-tiles", html, StringComparison.Ordinal);
        Assert.Contains(">Büyükbaş</span>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void UstaYapi_theme_css_includes_hero_and_category_tile_skin()
    {
        var cssPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "Themes",
            "codeislife.Zest.Theme.UstaYapi",
            "wwwroot",
            "public",
            "css",
            "theme.css"));

        Assert.True(File.Exists(cssPath), $"Missing skin CSS at {cssPath}");
        var css = File.ReadAllText(cssPath);

        Assert.Contains(".zest-widget-hero", css, StringComparison.Ordinal);
        Assert.Contains("100vw", css, StringComparison.Ordinal);
        Assert.Contains(".zest-widget-category-tiles", css, StringComparison.Ordinal);
        Assert.Contains("usta-hero-kenburn", css, StringComparison.Ordinal);
        Assert.Contains("usta-tile-reveal", css, StringComparison.Ordinal);
        Assert.Contains("--zest-accent: #c8102e", css, StringComparison.OrdinalIgnoreCase);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestWidgetStrategiesFromAssemblies(
            typeof(CalloutWidgetStrategy).Assembly,
            typeof(HeroSlideshowWidgetStrategy).Assembly,
            typeof(CategoryTilesWidgetStrategy).Assembly,
            typeof(QuoteFormWidgetStrategy).Assembly,
            typeof(TrustCountersWidgetStrategy).Assembly,
            typeof(ProjectGalleryWidgetStrategy).Assembly,
            typeof(FaqWidgetStrategy).Assembly,
            typeof(TestimonialWidgetStrategy).Assembly,
            typeof(ProductGridWidgetStrategy).Assembly,
            typeof(SpecListWidgetStrategy).Assembly);
        return services.BuildServiceProvider();
    }
}
