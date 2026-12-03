using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.Harbor;
using codeislife.Zest.Theme.UstaYapi;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

public sealed class DefaultThemeSurfaceTests
{
    [Fact]
    public void Default_theme_loads_embedded_manifest_with_required_zones()
    {
        var theme = new DefaultZestTheme();

        Assert.Equal("Zest.Theme.Default", theme.Manifest.Id);
        Assert.Equal(["Header", "Content", "Sidebar", "Footer"], theme.Manifest.ZoneIds);
        Assert.Contains(theme.Manifest.Zones, z => z.Role == ZestThemeZoneRole.Content);
        Assert.Contains(theme.Manifest.Zones, z => z.Id == "Sidebar" && z.Role == ZestThemeZoneRole.Pane);
        Assert.Contains(theme.Manifest.Assets, a =>
            a.Kind == ZestThemeAssetKind.Css &&
            a.Path.Contains("/themes/default/", StringComparison.Ordinal));
    }

    [Fact]
    public void AddZestThemes_registers_active_default_and_renders_zones()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        using var provider = services.BuildServiceProvider();

        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        var theme = provider.GetRequiredService<IZestTheme>();
        var renderer = provider.GetRequiredService<IThemePageRenderer>();

        Assert.Equal("Zest.Theme.Default", registry.ActiveThemeId);
        Assert.Equal(registry.GetActiveTheme().Manifest.Id, theme.Manifest.Id);

        var html = renderer.Render(theme, DefaultThemeZoneContent.Build(theme));

        Assert.Contains("data-theme-id=\"Zest.Theme.Default\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Header\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Content\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Footer\"", html, StringComparison.Ordinal);
        Assert.Contains("/themes/default/theme.css", html, StringComparison.Ordinal);
        Assert.Contains("Zest", html, StringComparison.Ordinal);
        Assert.Contains("code is life", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Registry_rejects_duplicate_theme_registration()
    {
        var validator = new PassThroughThemeActivationValidator();
        var registry = new ZestThemeRegistry(validator);
        var theme = new DefaultZestTheme();
        registry.Register(theme);

        Assert.Throws<InvalidOperationException>(() => registry.Register(new DefaultZestTheme()));
    }

    [Fact]
    public void AddZestThemes_discovers_harbor_and_can_activate()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(typeof(HarborZestTheme).Assembly);
        using var provider = services.BuildServiceProvider();

        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        Assert.Contains(registry.Themes, t => t.Manifest.Id == "Zest.Theme.Default");
        Assert.Contains(registry.Themes, t => t.Manifest.Id == "Zest.Theme.Harbor");

        registry.SetActive("Zest.Theme.Harbor");
        var active = provider.GetRequiredService<IZestTheme>();
        Assert.Equal("Zest.Theme.Harbor", registry.ActiveThemeId);
        Assert.Equal("Zest.Theme.Harbor", active.Manifest.Id);
        Assert.Contains(active.Manifest.Zones, z => z.Id == "Aside");
        Assert.Contains(active.Manifest.Assets, a => a.Path.Contains("/themes/harbor/", StringComparison.Ordinal));
    }

    [Fact]
    public void UstaYapi_theme_loads_embedded_manifest_with_floating_contact()
    {
        var theme = new UstaYapiZestTheme();

        Assert.Equal("Zest.Theme.UstaYapi", theme.Manifest.Id);
        Assert.Equal("UstaYapi", theme.Manifest.Name);
        Assert.Equal("0.1.0", theme.Manifest.Version);
        Assert.Equal(["Header", "Content", "Footer", "FloatingContact"], theme.Manifest.ZoneIds);
        Assert.Contains(theme.Manifest.Zones, z => z.Id == "FloatingContact" && z.Role == ZestThemeZoneRole.Pane);
        Assert.Contains(theme.Manifest.Zones, z => z.Role == ZestThemeZoneRole.Content);
        Assert.Contains(theme.Manifest.Assets, a =>
            a.Kind == ZestThemeAssetKind.Css &&
            a.Path.Contains("/themes/ustayapi/", StringComparison.Ordinal));
    }

    [Fact]
    public void AddZestThemes_discovers_ustayapi_and_can_activate()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(
            typeof(HarborZestTheme).Assembly,
            typeof(UstaYapiZestTheme).Assembly);
        using var provider = services.BuildServiceProvider();

        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        Assert.Contains(registry.Themes, t => t.Manifest.Id == "Zest.Theme.Default");
        Assert.Contains(registry.Themes, t => t.Manifest.Id == "Zest.Theme.Harbor");
        Assert.Contains(registry.Themes, t => t.Manifest.Id == "Zest.Theme.UstaYapi");

        registry.SetActive("Zest.Theme.UstaYapi");
        var active = provider.GetRequiredService<IZestTheme>();
        Assert.Equal("Zest.Theme.UstaYapi", registry.ActiveThemeId);
        Assert.Equal("Zest.Theme.UstaYapi", active.Manifest.Id);

        var html = provider.GetRequiredService<IThemePageRenderer>()
            .Render(active, DefaultThemeZoneContent.Build(active));

        Assert.Contains("data-theme-id=\"Zest.Theme.UstaYapi\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Header\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Content\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Footer\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"FloatingContact\"", html, StringComparison.Ordinal);
        Assert.Contains("data-floating-contact=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-floating-contact__slot--tel", html, StringComparison.Ordinal);
        Assert.Contains("zest-floating-contact__slot--wa", html, StringComparison.Ordinal);
        Assert.Contains("/themes/ustayapi/theme.css", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-zone-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-zone-id=\"Aside\"", html, StringComparison.Ordinal);
    }
}
