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

/// <summary>product-grid paketi — katalog canvas kartları + queryMode.</summary>
public sealed class ProductGridWidgetTests
{
    [Fact]
    public void Manifest_loader_parses_product_grid()
    {
        var manifest = ZestWidgetManifestLoader.LoadFromAssembly(typeof(ProductGridWidgetStrategy).Assembly);
        Assert.Equal("product-grid", manifest.Id);
        Assert.Equal("Ürün ızgarası", manifest.Label);
        Assert.Equal("0.2.0", manifest.Version);
        Assert.Contains(manifest.Fields, f => f.Key == "productsJson");
        Assert.Contains(manifest.Fields, f => f.Key == "viewAllHref");
        Assert.Contains(manifest.Fields, f => f.Key == "queryMode");
    }

    [Fact]
    public void Registry_includes_product_grid()
    {
        using var provider = BuildProvider();
        var registry = provider.GetRequiredService<IWidgetStrategyRegistry>();

        Assert.NotNull(registry.GetStrategy("product-grid"));
        Assert.Contains("product-grid", registry.Types);
        Assert.Equal(13, registry.Strategies.Count);
    }

    [Fact]
    public void Product_grid_defaults_with_view_all_and_quote_cta()
    {
        var strategy = new ProductGridWidgetStrategy();
        var html = strategy.RenderHtml(null);

        Assert.Contains("zest-widget-product-grid", html, StringComparison.Ordinal);
        Assert.Contains("data-product-grid=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains(">Örnek ürün A</span>", html, StringComparison.Ordinal);
        Assert.Contains(">Örnek ürün B</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler/ornek-urun-a\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler\"", html, StringComparison.Ordinal);
        Assert.Contains(">Tümü</a>", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-product-grid__quote-cta", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/teklif?urun=ornek-urun-a\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("zest-widget-product-grid__price", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_grid_respects_show_price()
    {
        var strategy = new ProductGridWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"Fiyatlı","productsJson":"[{\"title\":\"P\",\"slug\":\"p\",\"price\":\"1200\",\"showPrice\":true}]"}""");

        Assert.Contains(">Fiyatlı</h2>", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-product-grid__price", html, StringComparison.Ordinal);
        Assert.Contains(">1200 TL</p>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("zest-widget-product-grid__quote-cta", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_grid_encodes_html()
    {
        var strategy = new ProductGridWidgetStrategy();
        var html = strategy.RenderHtml(
            """{"heading":"<b>x</b>","productsJson":"[{\"title\":\"A&B\",\"slug\":\"ab\",\"summary\":\"<i>s</i>\",\"showPrice\":false}]"}""");

        Assert.DoesNotContain("<b>x</b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("A&amp;B", html, StringComparison.Ordinal);
        Assert.Contains("&lt;i&gt;s&lt;/i&gt;", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<i>s</i>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_renders_product_grid()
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
                                Type = "product-grid",
                                ConfigJson = "{\"heading\":\"Katalog\"}"
                            }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-widget-type=\"product-grid\"", html, StringComparison.Ordinal);
        Assert.Contains("zest-widget-product-grid", html, StringComparison.Ordinal);
        Assert.Contains(">Katalog</h2>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Embedded_templates_resolve()
    {
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ProductGridWidgetStrategy).Assembly, "product-grid"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ProductGridWidgetStrategy).Assembly, "product-grid.item"));
        Assert.NotNull(WidgetMarkupTemplateLoader.TryLoad(typeof(ProductGridWidgetStrategy).Assembly, "product-grid.quote-cta"));
    }

    [Fact]
    public void Product_grid_query_mode_uses_catalog_store()
    {
        var catalog = new StubCatalogStore(
        [
            new CatalogEntryDocument
            {
                Id = Guid.NewGuid(),
                ContentTypeAlias = ZestCatalogAliases.Product,
                Title = "Canlı Ürün",
                Slug = "canli-urun",
                IsPublished = true,
                UpdatedAtUtc = DateTimeOffset.UtcNow,
                Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [ZestCatalogFieldKeys.Summary] = "Query mode",
                    [ZestCatalogFieldKeys.CategorySlug] = "alpha",
                    [ZestCatalogFieldKeys.ShowPrice] = "false"
                }
            }
        ]);

        var strategy = new ProductGridWidgetStrategy(null, null, catalog);
        var html = strategy.RenderHtml(
            """{"heading":"Canlı","queryMode":true,"kategori":"alpha","sirala":"ad","limit":"3"}""");

        Assert.Contains(">Canlı Ürün</span>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler/canli-urun\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/urunler?kategori=alpha&amp;sirala=ad\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Örnek ürün A", html, StringComparison.Ordinal);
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

    private sealed class StubCatalogStore(IReadOnlyList<CatalogEntryDocument> products) : ICatalogStore
    {
        public Task<IReadOnlyList<CatalogEntryDocument>> ListAsync(
            string? contentTypeAlias = null,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult(products);

        public Task<CatalogEntryDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(products.FirstOrDefault(p => p.Id == id));

        public Task<CatalogEntryDocument?> GetBySlugAsync(
            string contentTypeAlias,
            string slug,
            bool publishedOnly = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult(products.FirstOrDefault(p =>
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
