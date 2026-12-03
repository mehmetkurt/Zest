using codeislife.Zest.Core.Settings;
using codeislife.Zest.Infrastructure.Settings;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.SpecList;
using Xunit;

namespace codeislife.Zest.Core.Tests.Settings;

/// <summary>Global <c>zest.settings.json</c> + widget defaults.</summary>
public sealed class ZestSettingsTests
{
    [Fact]
    public void Loader_reads_embedded_settings()
    {
        var settings = ZestSettingsLoader.LoadEmbedded();
        Assert.Equal("0.2.3", settings.Version);
        Assert.NotNull(settings.GetWidgetDefaults("category-tiles"));
        Assert.Equal("Kategoriler", settings.GetWidgetString("category-tiles", "heading"));
        Assert.Equal(2, settings.GetWidgetArray("category-tiles", "tiles").Count);
        Assert.Equal(4, settings.GetWidgetArray("faq", "items").Count);
        Assert.Equal(3, settings.GetWidgetArray("testimonial", "items").Count);
        Assert.Equal("Müşteri görüşleri", settings.GetWidgetString("testimonial", "heading"));
        Assert.Equal("Teklif Al", settings.GetWidgetString("quote-form", "heading"));
        Assert.True(settings.GetWidgetArray("quote-form", "fields").Count >= 5);
        Assert.Equal("Ürünler", settings.GetWidgetString("product-grid", "heading"));
        Assert.Equal(2, settings.GetWidgetArray("product-grid", "products").Count);
        Assert.Equal("Teknik özellikler", settings.GetWidgetString("spec-list", "heading"));
        Assert.Equal(3, settings.GetWidgetArray("spec-list", "specs").Count);
        Assert.Equal("Zest", settings.GetChromeString("brand"));
        Assert.True(settings.GetHeaderNav().Count >= 3);
        Assert.True(settings.GetFooterNav().Count >= 2);
        Assert.Contains(settings.GetFooterNav(), n => n.Href == "/kvkk");
        Assert.Contains(settings.GetFooterNav(), n => n.Href == "/teklif");
        Assert.True(settings.GetDisclosureBand().Enabled);
        Assert.Equal("Zest", settings.GetOrganization().Name);
        Assert.Equal("TR", settings.GetOrganization().Address?.AddressCountry);
        Assert.True(settings.GetFloatingContact().Enabled);
        Assert.True(settings.GetFloatingContact().Tel.Enabled);
        Assert.True(settings.GetFloatingContact().WhatsApp.Enabled);
        Assert.False(settings.GetFloatingContact().Mailto.Enabled);
    }

    [Fact]
    public void Overlay_settings_prefer_store_chrome_and_organization()
    {
        var store = new InMemoryZestSiteSettingsStore();
        store.SaveOverlay(new ZestSiteSettingsOverlay
        {
            Brand = "Acme",
            HeaderNav =
            [
                new ZestChromeNavItem { Label = "Home", Href = "/", Enabled = true },
                new ZestChromeNavItem { Label = "Hidden", Href = "/x", Enabled = false }
            ],
            FooterNav =
            [
                new ZestChromeNavItem { Label = "Privacy", Href = "/privacy", Enabled = true },
                new ZestChromeNavItem { Label = "Hidden Footer", Href = "/x", Enabled = false }
            ],
            DisclosureBand = new ZestDisclosureBandSettings
            {
                Enabled = false,
                Text = "off"
            },
            Organization = new ZestOrganizationSettings
            {
                Name = "Acme Org",
                Telephone = "+90 555",
                SameAs = ["https://example.com"]
            }
        });

        var settings = new OverlayZestSettings(ZestSettingsLoader.LoadEmbedded(), store);
        Assert.Equal("Acme", settings.GetChromeString("brand"));
        Assert.Single(settings.GetHeaderNav());
        Assert.Equal(2, settings.GetHeaderNav(includeDisabled: true).Count);
        Assert.Single(settings.GetFooterNav());
        Assert.Equal("/privacy", settings.GetFooterNav()[0].Href);
        Assert.Equal(2, settings.GetFooterNav(includeDisabled: true).Count);
        Assert.False(settings.GetDisclosureBand().Enabled);
        Assert.Equal("Acme Org", settings.GetOrganization().Name);
        Assert.Equal("+90 555", settings.GetOrganization().Telephone);
        Assert.NotNull(settings.GetWidgetDefaults("category-tiles"));
    }

    [Fact]
    public void Overlay_floating_contact_disables_chrome()
    {
        var store = new InMemoryZestSiteSettingsStore();
        store.SaveOverlay(new ZestSiteSettingsOverlay
        {
            FloatingContact = new ZestFloatingContactSettings { Enabled = false }
        });
        var settings = new OverlayZestSettings(ZestSettingsLoader.LoadEmbedded(), store);
        Assert.False(settings.GetFloatingContact().Enabled);
    }

    [Fact]
    public void Spec_list_defaults_come_from_settings()
    {
        var html = new SpecListWidgetStrategy().RenderHtml(null);
        Assert.Contains(">Ölçü</dt>", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-spec-list", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_grid_defaults_come_from_settings()
    {
        var html = new ProductGridWidgetStrategy().RenderHtml(null);
        Assert.Contains(">Örnek ürün A</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-product-grid__quote-cta", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Category_tiles_defaults_come_from_settings_not_csharp()
    {
        var html = new CategoryTilesWidgetStrategy().RenderHtml(null);
        Assert.Contains(">Büyükbaş</span>", html, StringComparison.Ordinal);
        Assert.Contains(">Küçükbaş</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler/buyukbas\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Faq_defaults_and_item_template_render()
    {
        var html = new FaqWidgetStrategy().RenderHtml(null);
        Assert.Contains("data-faq=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("<details", html, StringComparison.Ordinal);
        Assert.Contains("open", html, StringComparison.Ordinal);
        Assert.Contains("Türkiye geneli sevkiyat", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Quote_form_fields_come_from_settings_templates()
    {
        var html = new QuoteFormWidgetStrategy().RenderHtml("""{"heading":"Teklif"}""");
        Assert.Contains("name=\"phone\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"kvkk\"", html, StringComparison.Ordinal);
        Assert.Contains("required", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-quote-form__submit", html, StringComparison.Ordinal);
    }
}
