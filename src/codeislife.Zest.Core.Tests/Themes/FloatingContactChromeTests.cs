using codeislife.Zest.Core.Settings;
using codeislife.Zest.Infrastructure.Settings;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.UstaYapi;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

/// <summary>Phase 7 · Floating contact chrome — config-driven slots.</summary>
public sealed class FloatingContactChromeTests
{
    [Fact]
    public void Render_uses_settings_slots_and_org_telephone_fallback()
    {
        var store = new InMemoryZestSiteSettingsStore();
        store.SaveOverlay(new ZestSiteSettingsOverlay
        {
            Organization = new ZestOrganizationSettings { Telephone = "+90 (532) 111 22 33" },
            FloatingContact = new ZestFloatingContactSettings
            {
                Enabled = true,
                AriaLabel = "İletişim",
                Tel = new ZestFloatingContactSlot
                {
                    Enabled = true,
                    Href = "tel:",
                    Label = "Ara",
                    AriaLabel = "Telefon ile ara"
                },
                WhatsApp = new ZestFloatingContactSlot
                {
                    Enabled = true,
                    Href = "https://wa.me/",
                    Label = "WA",
                    AriaLabel = "WhatsApp"
                },
                Mailto = new ZestFloatingContactSlot { Enabled = false }
            }
        });

        var settings = new OverlayZestSettings(ZestSettingsLoader.LoadEmbedded(), store);
        var html = DefaultThemeZoneContent.RenderFloatingContact(settings);

        Assert.Contains("data-floating-contact=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"tel:905321112233\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://wa.me/905321112233\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("slot--mailto", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Disabled_floating_contact_renders_empty()
    {
        var settings = ZestSettingsLoader.Parse("""
            {
              "version": "test",
              "chrome": {
                "floatingContact": { "enabled": false }
              },
              "widgets": {}
            }
            """);

        Assert.Equal(string.Empty, DefaultThemeZoneContent.RenderFloatingContact(settings));
    }

    [Fact]
    public void Default_theme_page_injects_floating_chrome_without_zone()
    {
        var theme = new DefaultZestTheme();
        Assert.DoesNotContain(theme.Manifest.Zones, z => z.Id == "FloatingContact");

        var html = new DefaultThemePageRenderer()
            .Render(theme, DefaultThemeZoneContent.Build(theme));

        Assert.Contains("data-chrome-floating=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("data-floating-contact=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-floating-contact__slot--tel", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Usta_theme_zone_uses_settings_without_page_level_duplicate()
    {
        var theme = new UstaYapiZestTheme();
        var html = new DefaultThemePageRenderer()
            .Render(theme, DefaultThemeZoneContent.Build(theme));

        Assert.Contains("data-zone-id=\"FloatingContact\"", html, StringComparison.Ordinal);
        Assert.Contains("data-floating-contact=\"true\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-chrome-floating=\"true\"", html, StringComparison.Ordinal);
        var count = 0;
        var idx = 0;
        while ((idx = html.IndexOf("data-floating-contact=\"true\"", idx, StringComparison.Ordinal)) >= 0)
        {
            count++;
            idx += 1;
        }

        Assert.Equal(1, count);
    }
}
