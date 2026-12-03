using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Seo;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Theme.UstaYapi;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Seo;

/// <summary>OG/Twitter/canonical + robots/sitemap — Public SEO yüzeyleri.</summary>
public sealed class ZestPublicSeoTests
{
    [Fact]
    public void Theme_renderer_emits_og_twitter_canonical_meta()
    {
        var theme = new UstaYapiZestTheme();
        var renderer = new DefaultThemePageRenderer();
        var seo = new ZestSeoMeta
        {
            Title = "Ana Sayfa",
            Description = "Galvaniz atolyesi",
            CanonicalUrl = "https://example.test/",
            ImageUrl = "https://example.test/hero.jpg",
            SiteName = "UstaYapi",
            OgType = "website"
        };

        var html = renderer.Render(theme, DefaultThemeZoneContent.Build(theme), documentTitle: "Ana Sayfa", seo: seo);

        Assert.Contains("<title>Ana Sayfa — Zest</title>", html, StringComparison.Ordinal);
        Assert.Contains("meta name=\"description\" content=\"Galvaniz atolyesi\"", html, StringComparison.Ordinal);
        Assert.Contains("link rel=\"canonical\" href=\"https://example.test/\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:title\" content=\"Ana Sayfa\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:description\" content=\"Galvaniz atolyesi\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:image\" content=\"https://example.test/hero.jpg\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:url\" content=\"https://example.test/\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:site_name\" content=\"UstaYapi\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"twitter:card\" content=\"summary_large_image\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"twitter:image\" content=\"https://example.test/hero.jpg\"", html, StringComparison.Ordinal);
        Assert.Contains("data-theme-id=\"Zest.Theme.UstaYapi\"", html, StringComparison.Ordinal);
        // JSON-LD/breadcrumb boş bırakıldığında chrome eklenmez (geriye uyum)
        Assert.DoesNotContain("application/ld+json", html, StringComparison.Ordinal);
        Assert.DoesNotContain("zest-breadcrumb", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Composer_builds_page_meta_from_canvas_and_theme()
    {
        var theme = new UstaYapiZestTheme();
        var composer = new ZestPublicSeoComposer();
        var page = new DynamicPageDocument
        {
            Id = Guid.NewGuid(),
            Title = "Kampanya",
            Slug = "kampanya",
            Status = PagePublicationStatus.Published,
            LiveRows =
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
                                    Type = "hero-slideshow",
                                    ConfigJson = """{"headline":"H1","support":"Destek metni","src":"/media/hero.webp"}"""
                                }
                            ]
                        }
                    ]
                }
            ]
        };

        var seo = composer.ForLivePage(page, theme, "https://site.test", "/kampanya", "Zest Default");

        Assert.Equal("Kampanya", seo.Title);
        Assert.Equal("Destek metni", seo.Description);
        Assert.Equal("https://site.test/kampanya", seo.CanonicalUrl);
        Assert.Equal("https://site.test/media/hero.webp", seo.ImageUrl);
        Assert.Equal("Zest Default", seo.SiteName);
    }

    [Fact]
    public void Composer_builds_product_meta_from_catalog_fields()
    {
        var theme = new UstaYapiZestTheme();
        var composer = new ZestPublicSeoComposer();
        var product = new CatalogEntryDocument
        {
            Id = Guid.NewGuid(),
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = "Örnek Yemlik",
            Slug = "ornek-yemlik",
            IsPublished = true,
            Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [ZestCatalogFieldKeys.SeoTitle] = "Örnek Yemlik | Katalog",
                [ZestCatalogFieldKeys.SeoDescription] = "Büyükbaş yemlik örnek ürün.",
                [ZestCatalogFieldKeys.OgImage] = "/media/yemlik-og.jpg"
            }
        };

        var seo = composer.ForCatalogProduct(
            product,
            theme,
            "https://site.test",
            "/urunler/ornek-yemlik",
            "UstaYapi");

        Assert.Equal("Örnek Yemlik | Katalog", seo.Title);
        Assert.Equal("Büyükbaş yemlik örnek ürün.", seo.Description);
        Assert.Equal("https://site.test/urunler/ornek-yemlik", seo.CanonicalUrl);
        Assert.Equal("https://site.test/media/yemlik-og.jpg", seo.ImageUrl);
        Assert.Equal("product", seo.OgType);
    }

    [Fact]
    public void Robots_txt_points_to_sitemap_and_disallows_internal()
    {
        var composer = new ZestPublicSeoComposer();
        var robots = composer.BuildRobotsTxt("https://site.test");

        Assert.Contains("User-agent: *", robots, StringComparison.Ordinal);
        Assert.Contains("Allow: /", robots, StringComparison.Ordinal);
        Assert.Contains("Disallow: /_zest/", robots, StringComparison.Ordinal);
        Assert.Contains("Disallow: /api/", robots, StringComparison.Ordinal);
        Assert.Contains("Sitemap: https://site.test/sitemap.xml", robots, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sitemap_includes_static_routes_pages_and_catalog()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();
        var catalog = provider.GetRequiredService<ICatalogStore>();
        var sitemap = provider.GetRequiredService<IZestSitemapBuilder>();

        var created = await drafts.CreateAsync("İletişim", "iletisim");
        await drafts.SaveDraftAsync(
            created.Id,
            "İletişim",
            "iletisim",
            [new CanvasRow { Cells = [new CanvasCell { Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"İletişim\"}" }] }] }]);
        await publisher.PublishAsync(created.Id);

        await catalog.CreateAsync(new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = "SEO Ürün",
            Slug = "seo-urun",
            Publish = true,
            Values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                [ZestCatalogFieldKeys.Summary] = "Özet"
            }
        });

        var xml = await sitemap.BuildXmlAsync("https://site.test");

        Assert.Contains("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/urunler</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/projeler</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/yazi</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/teklif</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/partner</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/kvkk</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/iletisim</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/urunler/seo-urun</loc>", xml, StringComparison.Ordinal);

        await catalog.CreateAsync(new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Project,
            Title = "SEO Proje",
            Slug = "seo-proje",
            Publish = true,
            Values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                [ZestCatalogFieldKeys.Summary] = "Proje özet"
            }
        });
        await catalog.CreateAsync(new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Article,
            Title = "SEO Makale",
            Slug = "seo-makale",
            Publish = true,
            Values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                [ZestCatalogFieldKeys.Summary] = "Makale özet",
                [ZestCatalogFieldKeys.Body] = "Gövde"
            }
        });
        xml = await sitemap.BuildXmlAsync("https://site.test");
        Assert.Contains("<loc>https://site.test/projeler/seo-proje</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<loc>https://site.test/yazi/seo-makale</loc>", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Public_live_page_render_includes_seo_when_provided()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();
        var theme = provider.GetRequiredService<IZestTheme>();
        var renderer = provider.GetRequiredService<IPublicLivePageRenderer>();
        var composer = provider.GetRequiredService<IZestPublicSeoComposer>();

        var created = await drafts.CreateAsync("Kampanya", "kampanya");
        await drafts.SaveDraftAsync(
            created.Id,
            "Kampanya",
            "kampanya",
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
                                    Type = "hero-slideshow",
                                    ConfigJson = """{"headline":"LIVE","support":"SEO destek","src":"/img/a.jpg"}"""
                                },
                                new CanvasWidget
                                {
                                    Type = "heading",
                                    ConfigJson = """{"text":"LIVE"}"""
                                }
                            ]
                        }
                    ]
                }
            ]);
        await publisher.PublishAsync(created.Id);
        var live = await publisher.GetLiveBySlugAsync("kampanya");
        Assert.NotNull(live);

        var seo = composer.ForLivePage(live!, theme, "https://pub.test", "/kampanya");
        var html = await renderer.RenderAsync(live!, theme, seo);

        Assert.Contains("property=\"og:title\" content=\"Kampanya\"", html, StringComparison.Ordinal);
        Assert.Contains("property=\"og:description\" content=\"SEO destek\"", html, StringComparison.Ordinal);
        Assert.Contains("link rel=\"canonical\" href=\"https://pub.test/kampanya\"", html, StringComparison.Ordinal);
        Assert.Contains(">LIVE</h1>", html, StringComparison.Ordinal);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestInfrastructureStubs();
        services.AddZestThemesFromAssemblies(typeof(UstaYapiZestTheme).Assembly);
        new ContentsFeature().ConfigureServices(services);
        services.AddSingleton<ICatalogStore, InMemoryCatalogStore>();
        return services.BuildServiceProvider();
    }

    /// <summary>Sitemap birim testi için hafif katalog store.</summary>
    private sealed class InMemoryCatalogStore : ICatalogStore
    {
        private readonly List<CatalogEntryDocument> _entries = [];

        public Task<IReadOnlyList<CatalogEntryDocument>> ListAsync(
            string? contentTypeAlias = null,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<CatalogEntryDocument> q = _entries;
            if (!string.IsNullOrWhiteSpace(contentTypeAlias))
                q = q.Where(e => string.Equals(e.ContentTypeAlias, contentTypeAlias, StringComparison.OrdinalIgnoreCase));
            if (publishedOnly)
                q = q.Where(e => e.IsPublished);
            return Task.FromResult<IReadOnlyList<CatalogEntryDocument>>(q.ToList());
        }

        public Task<CatalogEntryDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_entries.FirstOrDefault(e => e.Id == id));

        public Task<CatalogEntryDocument?> GetBySlugAsync(
            string contentTypeAlias,
            string slug,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
        {
            var match = _entries.FirstOrDefault(e =>
                string.Equals(e.ContentTypeAlias, contentTypeAlias, StringComparison.OrdinalIgnoreCase)
                && string.Equals(e.Slug, slug, StringComparison.OrdinalIgnoreCase)
                && (!publishedOnly || e.IsPublished));
            return Task.FromResult(match);
        }

        public Task<CatalogEntryDocument> CreateAsync(
            CatalogEntryInput input,
            CancellationToken cancellationToken = default)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (input.Values is not null)
            {
                foreach (var (key, value) in input.Values)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        values[key] = value!;
                }
            }

            var doc = new CatalogEntryDocument
            {
                Id = Guid.NewGuid(),
                ContentTypeAlias = input.ContentTypeAlias,
                Title = input.Title,
                Slug = input.Slug ?? input.Title.ToLowerInvariant().Replace(' ', '-'),
                IsPublished = input.Publish ?? false,
                Values = values,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };
            _entries.Add(doc);
            return Task.FromResult(doc);
        }

        public Task<CatalogEntryDocument?> UpdateAsync(
            Guid id,
            CatalogEntryInput input,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }
}
