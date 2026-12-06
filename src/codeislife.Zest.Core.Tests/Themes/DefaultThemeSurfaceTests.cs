using codeislife.Zest.Core.Assets;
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
            a.Kind == ZestAssetKind.Css &&
            a.Surface == ZestAssetSurface.Public &&
            a.Path == "public/css/theme.css");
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
        Assert.Contains("/_content/codeislife.Zest.Theme.Default/public/css/theme.css?v=0.3.0", html, StringComparison.Ordinal);
        Assert.Contains("Zest", html, StringComparison.Ordinal);
        Assert.Contains("code is life", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Registry_rejects_duplicate_theme_registration()
    {
        var validator = new PassThroughThemeActivationValidator();
        var registry = new ZestThemeRegistry(validator, new InMemoryActiveThemeStore());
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
        Assert.Contains(active.Manifest.Assets, a => a.Path == "public/css/theme.css");
    }

    [Fact]
    public void UstaYapi_theme_loads_embedded_manifest_with_floating_contact()
    {
        var theme = new UstaYapiZestTheme();

        Assert.Equal("Zest.Theme.UstaYapi", theme.Manifest.Id);
        Assert.Equal("UstaYapi", theme.Manifest.Name);
        Assert.Equal("0.3.0", theme.Manifest.Version);
        Assert.Equal(["Header", "Content", "Footer", "FloatingContact"], theme.Manifest.ZoneIds);
        Assert.Contains(theme.Manifest.Zones, z => z.Id == "FloatingContact" && z.Role == ZestThemeZoneRole.Pane);
        Assert.Contains(theme.Manifest.Zones, z => z.Role == ZestThemeZoneRole.Content);
        Assert.Contains(theme.Manifest.Assets, a =>
            a.Kind == ZestAssetKind.Css &&
            a.Surface == ZestAssetSurface.Public &&
            a.Path == "public/css/theme.css");
        Assert.Contains(theme.Manifest.Assets, a =>
            a.Kind == ZestAssetKind.Css &&
            a.Path.Contains("fonts.googleapis.com", StringComparison.OrdinalIgnoreCase) &&
            a.Path.Contains("display=swap", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("Galvaniz", theme.Manifest.Description, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("#C8102E", theme.Manifest.Description, StringComparison.OrdinalIgnoreCase);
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
        Assert.Contains("aria-label=\"Telefon ile ara\"", html, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"WhatsApp ile yaz\"", html, StringComparison.Ordinal);
        Assert.Contains("Hızlı iletişim", html, StringComparison.Ordinal);
        Assert.Contains("zest-skip-link", html, StringComparison.Ordinal);
        Assert.Contains("href=\"#zest-content\"", html, StringComparison.Ordinal);
        Assert.Contains("fonts.googleapis.com", html, StringComparison.Ordinal);
        Assert.Contains("rel=\"preconnect\"", html, StringComparison.Ordinal);
        Assert.Contains("/_content/codeislife.Zest.Theme.UstaYapi/public/css/theme.css?v=0.3.0", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-zone-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-zone-id=\"Aside\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void UstaYapi_public_theme_css_locks_galvaniz_accent_and_tokens()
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

        Assert.Contains("--zest-accent: #c8102e", css, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("--zest-shell: #12151a", css, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("--zest-metal: #8b939c", css, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Barlow Condensed", css, StringComparison.Ordinal);
        Assert.Contains("IBM Plex Sans", css, StringComparison.Ordinal);
        Assert.Contains("FloatingContact", css, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion", css, StringComparison.Ordinal);
        Assert.Contains(".zest-skip-link", css, StringComparison.Ordinal);
        Assert.Contains("focus-visible", css, StringComparison.Ordinal);
        Assert.Contains("--zest-on-accent: #ffffff", css, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("@import url(\"https://fonts.googleapis.com", css, StringComparison.Ordinal);
        Assert.DoesNotContain("#F4F1EA", css, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("purple", css, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Page_renderer_emits_skip_link_for_default_theme()
    {
        var theme = new DefaultZestTheme();
        var html = new DefaultThemePageRenderer().Render(theme, DefaultThemeZoneContent.Build(theme));

        Assert.Contains("class=\"zest-skip-link\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"#zest-content\"", html, StringComparison.Ordinal);
        Assert.Contains("İçeriğe atla", html, StringComparison.Ordinal);
        Assert.Contains("id=\"zest-content\"", html, StringComparison.Ordinal);
    }
}

