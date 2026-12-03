using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Infrastructure.Seo;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Harbor;
using Xunit;

namespace codeislife.Zest.Core.Tests.Seo;

/// <summary>Phase 6 — JSON-LD (Organization/Product) + BreadcrumbList / HTML chrome.</summary>
public sealed class ZestJsonLdBreadcrumbTests
{
    [Fact]
    public void Organization_jsonld_includes_local_business()
    {
        var json = ZestJsonLdBuilder.Organization("Acme", "https://site.test", "Açıklama");
        Assert.Contains("\"Organization\"", json, StringComparison.Ordinal);
        Assert.Contains("\"LocalBusiness\"", json, StringComparison.Ordinal);
        Assert.Contains("\"Acme\"", json, StringComparison.Ordinal);
        Assert.Contains("https://site.test/", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Organization_jsonld_emits_optional_local_business_fields()
    {
        var org = new ZestOrganizationSettings
        {
            Name = "Acme Org",
            Telephone = "+90 212",
            Email = "a@example.com",
            LogoUrl = "/logo.png",
            Address = new ZestPostalAddressSettings
            {
                AddressLocality = "İstanbul",
                AddressCountry = "TR"
            },
            SameAs = ["https://example.com/acme"]
        };

        var json = ZestJsonLdBuilder.Organization(
            "Fallback",
            "https://site.test",
            organization: org);
        Assert.Contains("telephone", json, StringComparison.Ordinal);
        Assert.Contains("email", json, StringComparison.Ordinal);
        Assert.Contains("PostalAddress", json, StringComparison.Ordinal);
        Assert.Contains("sameAs", json, StringComparison.Ordinal);
        Assert.Contains("/logo.png", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_jsonld_omits_offer_without_show_price()
    {
        var product = NewProduct("Yemlik", "yemlik", new Dictionary<string, string>
        {
            [ZestCatalogFieldKeys.Price] = "1000",
            [ZestCatalogFieldKeys.ShowPrice] = "false",
            [ZestCatalogFieldKeys.Sku] = "SKU-1"
        });

        var json = ZestJsonLdBuilder.Product(product, "https://site.test", "/urunler/yemlik", "Özet");
        Assert.NotNull(json);
        Assert.Contains("\"@type\":\"Product\"", json, StringComparison.Ordinal);
        Assert.Contains("\"sku\":\"SKU-1\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"Offer\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_jsonld_emits_offer_when_show_price()
    {
        var product = NewProduct("Yemlik", "yemlik", new Dictionary<string, string>
        {
            [ZestCatalogFieldKeys.Price] = "1250,50",
            [ZestCatalogFieldKeys.ShowPrice] = "true"
        });

        var json = ZestJsonLdBuilder.Product(product, "https://site.test", "/urunler/yemlik");
        Assert.NotNull(json);
        Assert.Contains("\"@type\":\"Offer\"", json!, StringComparison.Ordinal);
        Assert.Contains("\"priceCurrency\":\"TRY\"", json, StringComparison.Ordinal);
        Assert.Contains("\"price\":\"1250.50\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Breadcrumb_list_and_html_align()
    {
        var items = ZestJsonLdBuilder.BuildTrail(
            "https://site.test",
            ("Ana Sayfa", "/"),
            ("Ürünler", "/urunler"),
            ("Yemlik", "/urunler/yemlik"));

        var ld = ZestJsonLdBuilder.BreadcrumbList(items);
        Assert.NotNull(ld);
        Assert.Contains("\"BreadcrumbList\"", ld, StringComparison.Ordinal);
        Assert.Contains("\"position\":1", ld, StringComparison.Ordinal);
        Assert.Contains("\"position\":3", ld, StringComparison.Ordinal);
        Assert.Contains("https://site.test/urunler/yemlik", ld, StringComparison.Ordinal);

        var html = ZestJsonLdBuilder.RenderBreadcrumbHtml(items);
        Assert.Contains("class=\"zest-breadcrumb\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://site.test/\"", html, StringComparison.Ordinal);
        Assert.Contains("aria-current=\"page\"", html, StringComparison.Ordinal);
        Assert.Contains(">Yemlik</span>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Composer_product_meta_includes_jsonld_and_crumbs()
    {
        var theme = new HarborZestTheme();
        var composer = new ZestPublicSeoComposer();
        var product = NewProduct("Örnek", "ornek", new Dictionary<string, string>
        {
            [ZestCatalogFieldKeys.Summary] = "Özet",
            [ZestCatalogFieldKeys.ShowPrice] = "true",
            [ZestCatalogFieldKeys.Price] = "99"
        });

        var seo = composer.ForCatalogProduct(
            product,
            theme,
            "https://site.test",
            "/urunler/ornek",
            "Harbor",
            categoryTitle: "Kategori A",
            categoryPath: "/urunler?kategori=a");

        Assert.Equal(3, seo.JsonLdDocuments.Count);
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("Organization", StringComparison.Ordinal));
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("\"Product\"", StringComparison.Ordinal));
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("BreadcrumbList", StringComparison.Ordinal));
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("\"Offer\"", StringComparison.Ordinal));
        Assert.True(seo.Breadcrumbs.Count >= 3);
        Assert.Equal("Ana Sayfa", seo.Breadcrumbs[0].Name);
        Assert.Equal("Ürünler", seo.Breadcrumbs[1].Name);
    }

    [Fact]
    public void Article_jsonld_and_composer_emit_article_schema()
    {
        var theme = new HarborZestTheme();
        var composer = new ZestPublicSeoComposer();
        var article = new CatalogEntryDocument
        {
            Id = Guid.NewGuid(),
            ContentTypeAlias = ZestCatalogAliases.Article,
            Title = "Örnek Makale",
            Slug = "ornek-makale",
            IsPublished = true,
            Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [ZestCatalogFieldKeys.Summary] = "Özet metin",
                [ZestCatalogFieldKeys.SeoTitle] = "SEO Makale",
                [ZestCatalogFieldKeys.Image] = "/img/a.jpg"
            },
            CreatedAtUtc = DateTimeOffset.Parse("2026-01-02T10:00:00Z"),
            UpdatedAtUtc = DateTimeOffset.Parse("2026-01-03T11:00:00Z")
        };

        var json = ZestJsonLdBuilder.Article(
            article,
            "https://site.test",
            "/yazi/ornek-makale",
            "Özet metin",
            "/img/a.jpg");
        Assert.NotNull(json);
        Assert.Contains("\"@type\":\"Article\"", json, StringComparison.Ordinal);
        Assert.Contains("\"headline\":", json, StringComparison.Ordinal);
        Assert.Contains("/yazi/ornek-makale", json, StringComparison.Ordinal);
        Assert.Contains("datePublished", json, StringComparison.Ordinal);
        Assert.Contains("dateModified", json, StringComparison.Ordinal);

        var seo = composer.ForArticleDetail(article, theme, "https://site.test", "Harbor");
        Assert.Equal("article", seo.OgType);
        Assert.Equal("SEO Makale", seo.Title);
        Assert.Equal(3, seo.JsonLdDocuments.Count);
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("\"Article\"", StringComparison.Ordinal));
        Assert.Contains(seo.JsonLdDocuments, d => d.Contains("BreadcrumbList", StringComparison.Ordinal));
        Assert.Equal("Yazılar", seo.Breadcrumbs[1].Name);
    }

    [Fact]
    public void Theme_renderer_emits_jsonld_scripts_and_breadcrumb_nav()
    {
        var theme = new HarborZestTheme();
        var renderer = new DefaultThemePageRenderer();
        var seo = new ZestSeoMeta
        {
            Title = "Ürün",
            Description = "Açıklama",
            CanonicalUrl = "https://site.test/urunler/x",
            SiteName = "Harbor",
            OgType = "product",
            Breadcrumbs = ZestJsonLdBuilder.BuildTrail(
                "https://site.test",
                ("Ana Sayfa", "/"),
                ("Ürünler", "/urunler"),
                ("Ürün", "/urunler/x")),
            JsonLdDocuments =
            [
                ZestJsonLdBuilder.Organization("Harbor", "https://site.test"),
                ZestJsonLdBuilder.BreadcrumbList(ZestJsonLdBuilder.BuildTrail(
                    "https://site.test",
                    ("Ana Sayfa", "/"),
                    ("Ürünler", "/urunler")))!
            ]
        };

        var html = renderer.Render(theme, DefaultThemeZoneContent.Build(theme), seo: seo);

        Assert.Contains("type=\"application/ld+json\"", html, StringComparison.Ordinal);
        Assert.Contains("\"Organization\"", html, StringComparison.Ordinal);
        Assert.Contains("\"BreadcrumbList\"", html, StringComparison.Ordinal);
        Assert.Contains("class=\"zest-breadcrumb\"", html, StringComparison.Ordinal);
        Assert.Contains("aria-current=\"page\"", html, StringComparison.Ordinal);
    }

    private static CatalogEntryDocument NewProduct(
        string title,
        string slug,
        IReadOnlyDictionary<string, string> values) =>
        new()
        {
            Id = Guid.NewGuid(),
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = title,
            Slug = slug,
            IsPublished = true,
            Values = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase),
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
}
