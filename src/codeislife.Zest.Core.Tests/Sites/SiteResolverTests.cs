using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Infrastructure.Sites;
using Xunit;

namespace codeislife.Zest.Core.Tests.Sites;

public sealed class SiteResolverTests
{
    private readonly StubZestSiteCatalog _catalog = new();
    private readonly HostHeaderSiteResolver _resolver;

    public SiteResolverTests()
    {
        _resolver = new HostHeaderSiteResolver(_catalog);
    }

    [Fact]
    public void Catalog_has_default_and_demo_sites()
    {
        Assert.Equal("default", _catalog.DefaultSite.Id);
        Assert.True(_catalog.DefaultSite.IsDefault);
        Assert.Equal("tr-TR", _catalog.DefaultSite.DefaultCultureName);
        Assert.NotNull(_catalog.FindById("demo"));
        Assert.Equal("en-US", _catalog.FindById("demo")!.DefaultCultureName);
    }

    [Fact]
    public void Explicit_site_id_wins()
    {
        var site = _resolver.Resolve(new ZestSiteResolveRequest(
            HostName: "localhost",
            ExplicitSiteId: "demo"));

        Assert.Equal("demo", site.Id);
    }

    [Fact]
    public void Host_header_maps_demo_localhost()
    {
        var site = _resolver.Resolve(new ZestSiteResolveRequest(
            HostName: "demo.localhost:5080",
            ExplicitSiteId: null));

        Assert.Equal("demo", site.Id);
        Assert.Equal("demo.localhost", site.HostName);
    }

    [Fact]
    public void Unknown_host_falls_back_to_default()
    {
        var site = _resolver.Resolve(new ZestSiteResolveRequest(
            HostName: "unknown.example",
            ExplicitSiteId: null));

        Assert.Equal("default", site.Id);
        Assert.True(site.IsDefault);
    }

    [Fact]
    public void Ambient_exposes_ui_and_content_culture_separately()
    {
        var ambient = new ZestRequestAmbient();
        var culture = new ZestCultureInfo("tr-TR", "Türkçe");
        ambient.Set(_catalog.DefaultSite, culture, uiCultureName: "tr-TR", contentCultureName: "en-US");

        IZestSiteContext siteContext = ambient;
        IZestCultureContext cultureContext = ambient;

        Assert.Equal("default", siteContext.Current.Id);
        Assert.Equal("tr-TR", cultureContext.UiCultureName);
        Assert.Equal("en-US", cultureContext.ContentCultureName);
        Assert.Equal("tr-TR", cultureContext.Current.Name);
    }

    [Fact]
    public void TryUpdate_renames_and_moves_hostname()
    {
        var catalog = new StubZestSiteCatalog();
        Assert.True(catalog.TryUpdate("demo", new ZestSiteUpdateInput
        {
            Name = "Demo Site",
            HostName = "preview.localhost",
            DefaultCultureName = "tr-TR"
        }));

        var demo = catalog.FindById("demo")!;
        Assert.Equal("Demo Site", demo.Name);
        Assert.Equal("preview.localhost", demo.HostName);
        Assert.Equal("tr-TR", demo.DefaultCultureName);
        Assert.False(demo.IsDefault);
        Assert.Equal("demo", catalog.FindByHost("preview.localhost")!.Id);
        Assert.Null(catalog.FindByHost("demo.localhost"));
    }

    [Fact]
    public void TryUpdate_rejects_hostname_conflict()
    {
        var catalog = new StubZestSiteCatalog();
        var ex = Assert.Throws<InvalidOperationException>(() =>
            catalog.TryUpdate("default", new ZestSiteUpdateInput { HostName = "demo.localhost" }));
        Assert.Contains("Hostname zaten kullanılıyor", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TryUpdate_clears_hostname_with_empty_string()
    {
        var catalog = new StubZestSiteCatalog();
        Assert.True(catalog.TryUpdate("demo", new ZestSiteUpdateInput { HostName = "" }));
        Assert.Null(catalog.FindById("demo")!.HostName);
        Assert.Null(catalog.FindByHost("demo.localhost"));
    }

    [Fact]
    public void Host_resolver_sees_catalog_edits()
    {
        var catalog = new StubZestSiteCatalog();
        Assert.True(catalog.TryUpdate("demo", new ZestSiteUpdateInput { HostName = "shop.localhost" }));
        var resolver = new HostHeaderSiteResolver(catalog);
        Assert.Equal("demo", resolver.Resolve(new ZestSiteResolveRequest("shop.localhost", null)).Id);
    }
}
