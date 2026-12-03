using codeislife.Zest.Core.Settings;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Default;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

/// <summary>Phase 6–8 · Header/Footer IA + KVKK disclosure — config-driven chrome (tema-agnostik).</summary>
public sealed class ChromeHeaderNavTests
{
    [Fact]
    public void Embedded_settings_expose_header_nav_without_usta_labels()
    {
        var settings = ZestSettingsLoader.LoadEmbedded();
        var enabled = settings.GetHeaderNav();
        var all = settings.GetHeaderNav(includeDisabled: true);

        Assert.Equal("Zest", settings.GetChromeString("brand"));
        Assert.Contains(enabled, n => n.Href == "/" && n.Label == "Ana sayfa");
        Assert.Contains(enabled, n => n.Href == "/urunler" && n.Label == "Ürünler");
        Assert.Contains(enabled, n => n.Href == "/teklif" && n.Label == "Teklif");
        Assert.DoesNotContain(enabled, n => n.Label.Contains("Kategori", StringComparison.Ordinal));
        Assert.Contains(all, n => n.Label == "Kategori 1" && !n.Enabled);
        Assert.Contains(all, n => n.Label == "Kategori 2" && !n.Enabled);
        Assert.DoesNotContain(all, n =>
            n.Label.Contains("Büyükbaş", StringComparison.OrdinalIgnoreCase)
            || n.Label.Contains("Küçükbaş", StringComparison.OrdinalIgnoreCase)
            || n.Label.Contains("Usta", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Header_zone_renders_enabled_nav_from_settings()
    {
        var settings = ZestSettingsLoader.Parse("""
            {
              "version": "test",
              "chrome": {
                "brand": "Demo CMS",
                "headerNav": [
                  { "label": "Ana sayfa", "href": "/", "enabled": true },
                  { "label": "Katalog", "href": "/urunler", "enabled": true },
                  { "label": "Kategori A", "href": "/urunler?kategori=a", "enabled": false },
                  { "label": "Teklif", "href": "/teklif", "enabled": true }
                ]
              },
              "widgets": {}
            }
            """);

        var theme = new DefaultZestTheme();
        var zones = DefaultThemeZoneContent.Build(theme, settings: settings);
        var header = zones["Header"];

        Assert.Contains("data-chrome-header=\"true\"", header, StringComparison.Ordinal);
        Assert.Contains("data-chrome-nav=\"true\"", header, StringComparison.Ordinal);
        Assert.Contains(">Demo CMS</p>", header, StringComparison.Ordinal);
        Assert.Contains("href=\"/\"", header, StringComparison.Ordinal);
        Assert.Contains(">Katalog</a>", header, StringComparison.Ordinal);
        Assert.Contains(">Teklif</a>", header, StringComparison.Ordinal);
        Assert.DoesNotContain("Kategori A", header, StringComparison.Ordinal);
        Assert.DoesNotContain("Büyükbaş", header, StringComparison.Ordinal);
    }

    [Fact]
    public void Disclosure_band_renders_when_enabled()
    {
        var settings = ZestSettingsLoader.Parse("""
            {
              "version": "test",
              "chrome": {
                "headerNav": [{ "label": "Ana sayfa", "href": "/", "enabled": true }],
                "disclosureBand": {
                  "enabled": true,
                  "text": "Kişisel veri notu.",
                  "linkLabel": "KVKK",
                  "linkHref": "/kvkk"
                }
              },
              "widgets": {}
            }
            """);

        var theme = new DefaultZestTheme();
        var html = new DefaultThemePageRenderer()
            .Render(theme, DefaultThemeZoneContent.Build(theme, settings: settings), settings: settings);

        Assert.Contains("data-disclosure-band=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("Kişisel veri notu.", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/kvkk\"", html, StringComparison.Ordinal);
        Assert.Contains(">KVKK</a>", html, StringComparison.Ordinal);
        Assert.Contains("data-disclosure-dismiss=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("zest.disclosure.dismissed", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Disclosure_band_omitted_when_disabled()
    {
        var settings = ZestSettingsLoader.Parse("""
            {
              "version": "test",
              "chrome": {
                "disclosureBand": { "enabled": false, "text": "gizli" }
              },
              "widgets": {}
            }
            """);

        var theme = new DefaultZestTheme();
        var html = new DefaultThemePageRenderer()
            .Render(theme, DefaultThemeZoneContent.Build(theme, settings: settings), settings: settings);

        Assert.DoesNotContain("data-disclosure-band", html, StringComparison.Ordinal);
        Assert.DoesNotContain("gizli", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Embedded_disclosure_band_defaults_on()
    {
        var band = ZestSettingsLoader.LoadEmbedded().GetDisclosureBand();
        Assert.True(band.Enabled);
        Assert.Equal("/kvkk", band.LinkHref);
        Assert.Contains("kişisel veri", band.Text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Embedded_settings_expose_footer_nav()
    {
        var settings = ZestSettingsLoader.LoadEmbedded();
        var footer = settings.GetFooterNav();
        Assert.Contains(footer, n => n.Href == "/kvkk" && n.Label.Contains("KVKK", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(footer, n => n.Href == "/teklif");
    }

    [Fact]
    public void Footer_zone_renders_enabled_nav_from_settings()
    {
        var settings = ZestSettingsLoader.Parse("""
            {
              "version": "test",
              "chrome": {
                "brand": "Demo CMS",
                "footerNav": [
                  { "label": "Gizlilik", "href": "/gizlilik", "enabled": true },
                  { "label": "Kapalı Footer", "href": "/kapali-footer", "enabled": false },
                  { "label": "Teklif", "href": "/teklif", "enabled": true }
                ]
              },
              "widgets": {}
            }
            """);

        var theme = new DefaultZestTheme();
        var zones = DefaultThemeZoneContent.Build(theme, settings: settings);
        var footer = zones["Footer"];

        Assert.Contains("data-chrome-footer=\"true\"", footer, StringComparison.Ordinal);
        Assert.Contains("data-chrome-footer-nav=\"true\"", footer, StringComparison.Ordinal);
        Assert.Contains("Demo CMS", footer, StringComparison.Ordinal);
        Assert.Contains("href=\"/gizlilik\"", footer, StringComparison.Ordinal);
        Assert.Contains(">Gizlilik</a>", footer, StringComparison.Ordinal);
        Assert.Contains("href=\"/teklif\"", footer, StringComparison.Ordinal);
        Assert.DoesNotContain("Kapalı Footer", footer, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/kapali-footer\"", footer, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/kvkk\"", footer, StringComparison.Ordinal);
    }
}
