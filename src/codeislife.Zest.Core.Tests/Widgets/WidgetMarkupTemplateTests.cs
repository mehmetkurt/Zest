using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Widgets;
using codeislife.Zest.Theme.UstaYapi;
using codeislife.Zest.Widget.Callout;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

/// <summary>Widget markup şablon motoru + tema override (callout dilimi).</summary>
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
    public void Loader_reads_ustayapi_callout_override()
    {
        var template = WidgetMarkupTemplateLoader.TryLoad(
            typeof(UstaYapiZestTheme).Assembly,
            "callout");

        Assert.NotNull(template);
        Assert.Contains("data-theme-skin=\"ustayapi\"", template, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout--usta", template, StringComparison.Ordinal);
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
    public void Resolver_prefers_active_ustayapi_over_package()
    {
        using var provider = BuildUstaProvider();
        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        registry.SetActive("Zest.Theme.UstaYapi");
        Assert.Equal("Zest.Theme.UstaYapi", registry.ActiveThemeId);

        var strategy = provider.GetServices<IWidgetRenderingStrategy>()
            .Single(s => s.WidgetType == "callout");

        var html = strategy.RenderHtml("""{"title":"Usta","text":"Not"}""");
        Assert.Contains("data-theme-skin=\"ustayapi\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-callout--usta", html, StringComparison.Ordinal);
        Assert.Contains(">Usta</strong>", html, StringComparison.Ordinal);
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

    private static ServiceProvider BuildUstaProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(typeof(UstaYapiZestTheme).Assembly);
        services.AddZestWidgetStrategiesFromAssemblies(typeof(CalloutWidgetStrategy).Assembly);
        return services.BuildServiceProvider();
    }
}
