using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.TrustCounters;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

/// <summary>spec-list paketi — ürün detay canvas özellik listesi.</summary>
public sealed class SpecListWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_spec_list()
    {
        var manifest = ZestWidgetManifestLoader.LoadFromAssembly(typeof(SpecListWidgetStrategy).Assembly);
        Assert.Equal("spec-list", manifest.Id);
        Assert.Equal("Özellik listesi", manifest.Label);
        Assert.Equal("0.1.0", manifest.Version);
        Assert.Contains(manifest.Fields, f => f.Key == "specsJson");
    }

    [Fact]
    public void Registry_includes_spec_list()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("spec-list"));
        Assert.Contains("spec-list", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Spec_list_defaults_render_dl_rows()
    {
        var html = new SpecListWidgetStrategy().RenderHtml(null);

        Assert.Contains("zest-widget-spec-list", html, StringComparison.Ordinal);
        Assert.Contains("data-spec-list=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains(">Ölçü</dt>", html, StringComparison.Ordinal);
        Assert.Contains(">Özel üretim</dd>", html, StringComparison.Ordinal);
        Assert.Contains(">Malzeme</dt>", html, StringComparison.Ordinal);
        Assert.Contains(">Sevkiyat</dt>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Spec_list_encodes_html()
    {
        var html = new SpecListWidgetStrategy().RenderHtml(
            """{"heading":"<b>x</b>","specsJson":"[{\"label\":\"A&B\",\"value\":\"<i>v</i>\"}]"}""");

        Assert.DoesNotContain("<b>x</b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
        Assert.Contains("&lt;i&gt;v&lt;/i&gt;", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_renders_spec_list()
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
                                Type = "spec-list",
                                ConfigJson = "{\"heading\":\"Specs\"}"
                            }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"spec-list\"", html, StringComparison.Ordinal);
        Assert.Contains(">Specs</h2>", html, StringComparison.Ordinal);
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
