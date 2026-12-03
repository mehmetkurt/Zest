using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Widget.Callout;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

/// <summary>IWidgetRenderingStrategy discovery/DI + Public canvas render.</summary>
public sealed class WidgetStrategyTests
{
    [Fact]
    public void Manifest_loader_parses_callout_embedded_resource()
    {
        var manifest = ZestWidgetManifestLoader.LoadFromAssembly(typeof(CalloutWidgetStrategy).Assembly);
        Assert.Equal("callout", manifest.Id);
        Assert.Equal("Vurgu kutusu", manifest.Label);
        Assert.Equal("0.1.0", manifest.Version);
        Assert.Contains(manifest.Fields, f => f.Key == "title");
        Assert.Contains(manifest.Fields, f => f.Key == "text");
    }

    [Fact]
    public void Discovery_finds_callout_strategy()
    {
        var types = ZestWidgetDiscovery.DiscoverStrategyTypes(typeof(CalloutWidgetStrategy).Assembly);
        Assert.Contains(types, t => t == typeof(CalloutWidgetStrategy));

        var strategies = ZestWidgetDiscovery.CreateStrategies(typeof(CalloutWidgetStrategy).Assembly);
        Assert.Contains(strategies, s => s.WidgetType == "callout");
    }

    [Fact]
    public void Registry_includes_builtins_and_callout_package()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("heading"));
        Assert.NotNull(registry.GetStrategy("text"));
        Assert.NotNull(registry.GetStrategy("image"));
        Assert.NotNull(registry.GetStrategy("callout"));
        Assert.Contains("callout", registry.Types);
        Assert.Equal(4, registry.Strategies.Count);
    }

    [Fact]
    public void Canvas_html_renders_callout_via_strategy()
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
                                Type = "callout",
                                ConfigJson = "{\"title\":\"Uyarı\",\"text\":\"Paket yüklü\"}"
                            }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"callout\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout", html, StringComparison.Ordinal);
        Assert.Contains(">Uyarı</strong>", html, StringComparison.Ordinal);
        Assert.Contains(">Paket yüklü</p>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_still_renders_builtin_heading()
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
                            new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"Merhaba\"}" }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains(">Merhaba</h1>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Callout_strategy_encodes_html()
    {
        var strategy = new CalloutWidgetStrategy();
        var html = strategy.RenderHtml("{\"title\":\"<b>x</b>\",\"text\":\"a&b\"}");
        Assert.DoesNotContain("<b>x</b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("a&amp;b", html, StringComparison.Ordinal);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestWidgetStrategiesFromAssemblies(typeof(CalloutWidgetStrategy).Assembly);
        return services.BuildServiceProvider();
    }
}
