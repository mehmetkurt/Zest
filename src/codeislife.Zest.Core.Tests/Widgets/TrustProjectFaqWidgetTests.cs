using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.TrustCounters;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

/// <summary>trust-counters + project-gallery + faq paketleri.</summary>
public sealed class TrustProjectFaqWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_trust_project_faq()
    {
        var trust = ZestWidgetManifestLoader.LoadFromAssembly(typeof(TrustCountersWidgetStrategy).Assembly);
        Assert.Equal("trust-counters", trust.Id);
        Assert.Equal("Güven sayaçları", trust.Label);
        Assert.Equal("0.1.0", trust.Version);
        Assert.Contains(trust.Fields, f => f.Key == "countersJson");

        var gallery = ZestWidgetManifestLoader.LoadFromAssembly(typeof(ProjectGalleryWidgetStrategy).Assembly);
        Assert.Equal("project-gallery", gallery.Id);
        Assert.Equal("0.2.0", gallery.Version);
        Assert.Contains(gallery.Fields, f => f.Key == "queryMode");
        Assert.Equal("Proje galerisi", gallery.Label);
        Assert.Contains(gallery.Fields, f => f.Key == "itemsJson");

        var faq = ZestWidgetManifestLoader.LoadFromAssembly(typeof(FaqWidgetStrategy).Assembly);
        Assert.Equal("faq", faq.Id);
        Assert.Equal("0.1.1", faq.Version);
        Assert.Equal("SSS", faq.Label);
        Assert.Contains(faq.Fields, f => f.Key == "itemsJson" && f.Kind == ZestWidgetFieldKind.List);
    }

    [Fact]
    public void Registry_includes_trust_project_faq()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("trust-counters"));
        Assert.NotNull(registry.GetStrategy("project-gallery"));
        Assert.NotNull(registry.GetStrategy("faq"));
        Assert.Contains("trust-counters", registry.Types);
        Assert.Contains("project-gallery", registry.Types);
        Assert.Contains("faq", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Trust_counters_defaults_without_stars()
    {
        var strategy = new TrustCountersWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-trust-counters", html, StringComparison.Ordinal);
        Assert.Contains("data-trust-counters=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains(">Yıl tecrübe</p>", html, StringComparison.Ordinal);
        Assert.Contains(">Türkiye geneli sevkiyat</p>", html, StringComparison.Ordinal);
        Assert.Contains(">Yerinde kurulum</p>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("★", html, StringComparison.Ordinal);
        Assert.DoesNotContain("star", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("rating", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Trust_counters_parses_json_and_encodes()
    {
        var strategy = new TrustCountersWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Güven","countersJson":"[{\"value\":\"<10>\",\"label\":\"A&B\",\"hint\":\"\"}]"}""");

        Assert.Contains(">Güven</h2>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;10&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<10>", html, StringComparison.Ordinal);
        Assert.DoesNotContain(">Yıl tecrübe</p>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Project_gallery_defaults_with_empty_media_slots()
    {
        var strategy = new ProjectGalleryWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-project-gallery", html, StringComparison.Ordinal);
        Assert.Contains("data-project-gallery=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-project-gallery__media--empty", html, StringComparison.Ordinal);
        Assert.Contains(">Kurulum örneği A</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/projeler/ornek-kurulum-a\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("★", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Project_gallery_query_mode_uses_catalog_store()
    {
        var catalog = new StubProjectCatalog(
        [
            new CatalogEntryDocument
            {
                Id = Guid.NewGuid(),
                ContentTypeAlias = ZestCatalogAliases.Project,
                Title = "Canlı Proje",
                Slug = "canli-proje",
                IsPublished = true,
                UpdatedAtUtc = DateTimeOffset.UtcNow,
                Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [ZestCatalogFieldKeys.Summary] = "Query mode",
                    [ZestCatalogFieldKeys.SortOrder] = "1"
                }
            }
        ]);

        var strategy = new ProjectGalleryWidgetStrategy(null, null, catalog);
        var html = strategy.RenderHtml("""{"heading":"Canlı","queryMode":true,"limit":"3"}""");

        Assert.Contains(">Canlı Proje</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/projeler/canli-proje\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Kurulum örneği A", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Project_gallery_parses_items_and_optional_href()
    {
        var strategy = new ProjectGalleryWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Galeri","itemsJson":"[{\"title\":\"<Proje>\",\"caption\":\"cap\",\"imageSrc\":\"/p.jpg\",\"imageAlt\":\"a\",\"href\":\"/galeri\"}]"}""");

        Assert.Contains(">Galeri</h2>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;Proje&gt;", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/galeri\"", html, StringComparison.Ordinal);
        Assert.Contains("src=\"/p.jpg\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<Proje>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Faq_defaults_include_sevkiyat_and_olcu()
    {
        var strategy = new FaqWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-faq", html, StringComparison.Ordinal);
        Assert.Contains("data-faq=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("<details", html, StringComparison.Ordinal);
        Assert.Contains("<summary", html, StringComparison.Ordinal);
        Assert.Contains("sevkiyat", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Özel ölçü", html, StringComparison.Ordinal);
        Assert.Contains(" open", html, StringComparison.Ordinal);
        Assert.DoesNotContain("★", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Faq_parses_items_json_and_encodes()
    {
        var strategy = new FaqWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"SSS","itemsJson":"[{\"question\":\"<Q>\",\"answer\":\"A&B\"}]"}""");

        Assert.Contains(">SSS</h2>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;Q&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<Q>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_renders_trust_project_faq()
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
                            new CanvasWidget { Type = "trust-counters", ConfigJson = "{}" },
                            new CanvasWidget { Type = "project-gallery", ConfigJson = "{}" },
                            new CanvasWidget { Type = "faq", ConfigJson = "{}" }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"trust-counters\"", html, StringComparison.Ordinal);
        Assert.Contains("data-widget-type=\"project-gallery\"", html, StringComparison.Ordinal);
        Assert.Contains("data-widget-type=\"faq\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-trust-counters", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-project-gallery", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-faq", html, StringComparison.Ordinal);
    }

    [Fact]
    public void UstaYapi_theme_css_includes_trust_project_faq_skin()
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

        Assert.Contains(".zest-widget-trust-counters", css, StringComparison.Ordinal);
        Assert.Contains(".zest-widget-project-gallery", css, StringComparison.Ordinal);
        Assert.Contains(".zest-widget-faq", css, StringComparison.Ordinal);
        Assert.Contains(".zest-widget-testimonial", css, StringComparison.Ordinal);
        Assert.Contains("usta-trust-reveal", css, StringComparison.Ordinal);
        Assert.Contains("usta-gallery-reveal", css, StringComparison.Ordinal);
        Assert.Contains("usta-faq-reveal", css, StringComparison.Ordinal);
        Assert.Contains("usta-testimonial-reveal", css, StringComparison.Ordinal);
        Assert.Contains("--zest-accent: #c8102e", css, StringComparison.OrdinalIgnoreCase);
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

    private sealed class StubProjectCatalog(IReadOnlyList<CatalogEntryDocument> projects) : ICatalogStore
    {
        public Task<IReadOnlyList<CatalogEntryDocument>> ListAsync(
            string? contentTypeAlias = null,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult(projects);

        public Task<CatalogEntryDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(projects.FirstOrDefault(p => p.Id == id));

        public Task<CatalogEntryDocument?> GetBySlugAsync(
            string contentTypeAlias,
            string slug,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult(projects.FirstOrDefault(p =>
                string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase)));

        public Task<CatalogEntryDocument> CreateAsync(
            CatalogEntryInput input,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<CatalogEntryDocument?> UpdateAsync(
            Guid id,
            CatalogEntryInput input,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }
}
