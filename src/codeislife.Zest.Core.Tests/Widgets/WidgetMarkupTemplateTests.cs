using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Widgets;
using codeislife.Zest.Infrastructure.Widgets.Builtin;
using codeislife.Zest.Theme.UstaYapi;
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

/// <summary>Widget markup şablon motoru + tema override + göç edilen paketler.</summary>
public sealed class WidgetMarkupTemplateTests
{
    [Fact]
    public void Engine_replaces_encoded_tokens()
    {
        var html = WidgetMarkupTemplateEngine.Render(
            "<b>{{title}}</b>-{{text}}",
            new Dictionary<string, string>
            {
                ["title"] = "A&amp;B",
                ["text"] = "ok"
            });

        Assert.Equal("<b>A&amp;B</b>-ok", html);
    }

    [Fact]
    public void Engine_unknown_token_becomes_empty()
    {
        var html = WidgetMarkupTemplateEngine.Render("{{missing}}x", new Dictionary<string, string>());
        Assert.Equal("x", html);
    }

    [Fact]
    public void Loader_reads_callout_package_embedded_template()
    {
        var template = WidgetMarkupTemplateLoader.TryLoad(
            typeof(CalloutWidgetStrategy).Assembly,
            "callout");

        Assert.NotNull(template);
        Assert.Contains("zest-widget-callout", template, StringComparison.Ordinal);
        Assert.Contains("{{title}}", template, StringComparison.Ordinal);
        Assert.Contains("{{text}}", template, StringComparison.Ordinal);
    }

    [Fact]
    public void Loader_reads_builtin_and_package_templates()
    {
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(HeadingWidgetStrategy).Assembly, "heading"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(TextWidgetStrategy).Assembly, "text"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ImageWidgetStrategy).Assembly, "image"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ImageWidgetStrategy).Assembly, "image.empty"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(HeroSlideshowWidgetStrategy).Assembly, "hero-slideshow"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(HeroSlideshowWidgetStrategy).Assembly, "hero-slideshow.media"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(CategoryTilesWidgetStrategy).Assembly, "category-tiles"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(CategoryTilesWidgetStrategy).Assembly, "category-tiles.item"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(TrustCountersWidgetStrategy).Assembly, "trust-counters"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ProjectGalleryWidgetStrategy).Assembly, "project-gallery"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(FaqWidgetStrategy).Assembly, "faq"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(FaqWidgetStrategy).Assembly, "faq.item"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(TestimonialWidgetStrategy).Assembly, "testimonial"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(TestimonialWidgetStrategy).Assembly, "testimonial.item"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(QuoteFormWidgetStrategy).Assembly, "quote-form"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(QuoteFormWidgetStrategy).Assembly, "quote-form.field"));
    }

    [Fact]
    public void Loader_reads_ustayapi_callout_and_hero_overrides()
    {
        var callout = WidgetMarkupTemplateLoader.TryLoad(
            typeof(UstaYapiZestTheme).Assembly,
            "callout");
        Assert.NotNull(callout);
        Assert.Contains("data-theme-skin=\"ustayapi\"", callout, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout--usta", callout, StringComparison.Ordinal);

        var hero = WidgetMarkupTemplateLoader.TryLoad(
            typeof(UstaYapiZestTheme).Assembly,
            "hero-slideshow");
        Assert.NotNull(hero);
        Assert.Contains("data-theme-skin=\"ustayapi\"", hero, StringComparison.Ordinal);
        Assert.Contains("zest-widget-hero--usta", hero, StringComparison.Ordinal);
    }

    [Fact]
    public void Callout_without_resolver_uses_package_template()
    {
        var strategy = new CalloutWidgetStrategy();
        var html = strategy.RenderHtml("""{"title":"T","text":"B"}""");
        Assert.Contains("zest-widget-callout", html, StringComparison.Ordinal);
        Assert.Contains(">T</strong>", html, StringComparison.Ordinal);
        Assert.Contains(">B</p>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-theme-skin", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Builtin_heading_text_image_use_templates()
    {
        var heading = new HeadingWidgetStrategy().RenderHtml("""{"text":"Merhaba"}""");
        Assert.Contains("zest-widget-heading", heading, StringComparison.Ordinal);
        Assert.Contains(">Merhaba</h1>", heading, StringComparison.Ordinal);

        var text = new TextWidgetStrategy().RenderHtml("""{"text":"Gövde"}""");
        Assert.Contains("zest-widget-text", text, StringComparison.Ordinal);
        Assert.Contains(">Gövde</p>", text, StringComparison.Ordinal);

        var emptyImage = new ImageWidgetStrategy().RenderHtml("""{"src":"","alt":"x"}""");
        Assert.Contains("zest-widget-image-empty", emptyImage, StringComparison.Ordinal);

        var image = new ImageWidgetStrategy().RenderHtml("""{"src":"/a.jpg","alt":"Atölye"}""");
        Assert.Contains("zest-widget-image", image, StringComparison.Ordinal);
        Assert.Contains("src=\"/a.jpg\"", image, StringComparison.Ordinal);
        Assert.Contains("alt=\"Atölye\"", image, StringComparison.Ordinal);
    }

    [Fact]
    public void Resolver_prefers_active_ustayapi_over_package_for_callout_and_hero()
    {
        using var provider = BuildUstaProvider();
        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        registry.SetActive("Zest.Theme.UstaYapi");
        Assert.Equal("Zest.Theme.UstaYapi", registry.ActiveThemeId);

        var callout = provider.GetServices<IWidgetRenderingStrategy>()
            .Single(s => s.WidgetType == "callout");
        var calloutHtml = callout.RenderHtml("""{"title":"Usta","text":"Not"}""");
        Assert.Contains("data-theme-skin=\"ustayapi\"", calloutHtml, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout--usta", calloutHtml, StringComparison.Ordinal);
        Assert.Contains(">Usta</strong>", calloutHtml, StringComparison.Ordinal);

        var hero = provider.GetServices<IWidgetRenderingStrategy>()
            .Single(s => s.WidgetType == "hero-slideshow");
        var heroHtml = hero.RenderHtml("""{"headline":"H"}""");
        Assert.Contains("data-theme-skin=\"ustayapi\"", heroHtml, StringComparison.Ordinal);
        Assert.Contains("zest-widget-hero--usta", heroHtml, StringComparison.Ordinal);
        Assert.Contains(">H</h1>", heroHtml, StringComparison.Ordinal);
    }

    [Fact]
    public void Resolver_falls_back_to_package_on_default_theme()
    {
        using var provider = BuildUstaProvider();
        // Default aktif kalsın
        var strategy = provider.GetServices<IWidgetRenderingStrategy>()
            .Single(s => s.WidgetType == "callout");

        var html = strategy.RenderHtml("""{"title":"D","text":"E"}""");
        Assert.DoesNotContain("data-theme-skin", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout", html, StringComparison.Ordinal);
        Assert.Contains(">D</strong>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void List_widgets_render_itemsHtml_via_templates()
    {
        var tiles = new CategoryTilesWidgetStrategy().RenderHtml(null);
        Assert.Contains("zest-widget-category-tiles", tiles, StringComparison.Ordinal);
        Assert.Contains(">Büyükbaş</span>", tiles, StringComparison.Ordinal);

        var trust = new TrustCountersWidgetStrategy().RenderHtml(null);
        Assert.Contains("data-trust-counters=\"true\"", trust, StringComparison.Ordinal);
        Assert.Contains(">15+</p>", trust, StringComparison.Ordinal);

        var gallery = new ProjectGalleryWidgetStrategy().RenderHtml(null);
        Assert.Contains("data-project-gallery=\"true\"", gallery, StringComparison.Ordinal);

        var faq = new FaqWidgetStrategy().RenderHtml(null);
        Assert.Contains("data-faq=\"true\"", faq, StringComparison.Ordinal);
        Assert.Contains("<details", faq, StringComparison.Ordinal);

        var testimonial = new TestimonialWidgetStrategy().RenderHtml(null);
        Assert.Contains("data-testimonial=\"true\"", testimonial, StringComparison.Ordinal);
        Assert.Contains("<blockquote", testimonial, StringComparison.Ordinal);

        var quote = new QuoteFormWidgetStrategy().RenderHtml("""{"heading":"Teklif"}""");
        Assert.Contains("data-quote-form=\"true\"", quote, StringComparison.Ordinal);
        Assert.Contains("name=\"phone\"", quote, StringComparison.Ordinal);
    }

    private static ServiceProvider BuildUstaProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(typeof(UstaYapiZestTheme).Assembly);
        services.AddZestWidgets();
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
