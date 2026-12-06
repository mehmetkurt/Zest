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

/// <summary>Phase 7 · testimonial — quote/name/role; sahte yıldız yok.</summary>
public sealed class TestimonialWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_testimonial()
    {
        var manifest = ZestWidgetManifestLoader.LoadFromAssembly(typeof(TestimonialWidgetStrategy).Assembly);
        Assert.Equal("testimonial", manifest.Id);
        Assert.Equal("Referans alıntı", manifest.Label);
        Assert.Equal("0.1.1", manifest.Version);
        Assert.Contains(
            manifest.Fields,
            f => f.Key == "itemsJson" && f.Kind == ZestWidgetFieldKind.List);
        Assert.DoesNotContain(
            manifest.Description ?? string.Empty,
            "yıldız",
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Registry_includes_testimonial()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("testimonial"));
        Assert.Contains("testimonial", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Defaults_render_quote_name_role_without_stars()
    {
        var strategy = new TestimonialWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-testimonial", html, StringComparison.Ordinal);
        Assert.Contains("data-testimonial=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains(">Ahmet K.</span>", html, StringComparison.Ordinal);
        Assert.Contains(">İşletme sahibi</span>", html, StringComparison.Ordinal);
        Assert.Contains("Ölçüye göre üretim", html, StringComparison.Ordinal);
        Assert.DoesNotContain("★", html, StringComparison.Ordinal);
        Assert.DoesNotContain("star", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("rating", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Config_json_parses_and_encodes()
    {
        var strategy = new TestimonialWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Görüşler","itemsJson":"[{\"quote\":\"A & B <ok>\",\"name\":\"Eve\",\"role\":\"CTO\"}]"}""");

        Assert.Contains(">Görüşler</h2>", html, StringComparison.Ordinal);
        Assert.Contains("A &amp; B &lt;ok&gt;", html, StringComparison.Ordinal);
        Assert.Contains(">Eve</span>", html, StringComparison.Ordinal);
        Assert.Contains(">CTO</span>", html, StringComparison.Ordinal);
        Assert.DoesNotContain(">Ahmet K.</span>", html, StringComparison.Ordinal);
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
