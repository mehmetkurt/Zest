using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Forms;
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

/// <summary>quote-form paketi + teklif seed / KVKK zorunlu checkbox.</summary>
public sealed class QuoteFormWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_quote_form()
    {
        var manifest = ZestWidgetManifestLoader.LoadFromAssembly(typeof(QuoteFormWidgetStrategy).Assembly);
        Assert.Equal("quote-form", manifest.Id);
        Assert.Equal("Teklif formu", manifest.Label);
        Assert.Equal("0.1.0", manifest.Version);
        Assert.Contains(manifest.Fields, f => f.Key == "formSlug");
        Assert.Contains(manifest.Fields, f => f.Key == "kvkkHref");
        Assert.Contains(manifest.Fields, f => f.Key == "productSlug");
    }

    [Fact]
    public void Registry_includes_quote_form()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("quote-form"));
        Assert.Contains("quote-form", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Quote_form_renders_phone_kvkk_and_product_prefill()
    {
        var strategy = new QuoteFormWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Teklif","productSlug":"ornek-yemlik","productTitle":"Örnek Yemlik","kvkkHref":"/kvkk"}""");

        Assert.Contains("zest-widget-quote-form", html, StringComparison.Ordinal);
        Assert.Contains("data-quote-form=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"phone\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"kvkk\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/kvkk\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"Örnek Yemlik\"", html, StringComparison.Ordinal);
        Assert.Contains("action=\"/teklif\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"name\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"product\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Quote_form_encodes_untrusted_config()
    {
        var strategy = new QuoteFormWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"<b>x</b>","productTitle":"A&B","kvkkLabel":"ok"}""");

        Assert.DoesNotContain("<b>x</b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_renders_quote_form()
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
                                Type = "quote-form",
                                ConfigJson = "{\"heading\":\"Teklif Al\"}"
                            }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"quote-form\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-quote-form", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Quote_seed_requires_phone_and_kvkk()
    {
        await using var provider = BuildFormsProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var definition = await runtime.GetPublishedDefinitionBySlugAsync(ZestFormSeeds.QuoteSlug);
        Assert.NotNull(definition);
        Assert.Contains(definition!.Fields, f => f.Key == "phone" && f.Required);
        Assert.Contains(definition.Fields, f => f.Key == "kvkk" && f.FieldType == FormFieldType.Checkbox && f.Required);

        var missing = await runtime.SubmitAsync(ZestFormSeeds.QuoteSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ali"
        });
        Assert.False(missing.Succeeded);
        Assert.True(missing.Errors.ContainsKey("phone"));
        Assert.True(missing.Errors.ContainsKey("kvkk"));

        var uncheckedKvkk = await runtime.SubmitAsync(ZestFormSeeds.QuoteSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ali",
            ["phone"] = "5551112233",
            ["kvkk"] = "false"
        });
        Assert.False(uncheckedKvkk.Succeeded);
        Assert.True(uncheckedKvkk.Errors.ContainsKey("kvkk"));

        var ok = await runtime.SubmitAsync(ZestFormSeeds.QuoteSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ali Veli",
            ["phone"] = "5551112233",
            ["product"] = "ornek-yemlik",
            ["kvkk"] = "true"
        });
        Assert.True(ok.Succeeded);
        Assert.Equal("ornek-yemlik", ok.Submission!.Values["product"]);
        Assert.Equal("true", ok.Submission.Values["kvkk"]);
    }

    [Fact]
    public void UstaYapi_theme_css_includes_quote_form_skin()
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
        Assert.Contains(".zest-widget-quote-form", css, StringComparison.Ordinal);
        Assert.Contains("usta-quote-in", css, StringComparison.Ordinal);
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

    private static ServiceProvider BuildFormsProvider()
    {
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
