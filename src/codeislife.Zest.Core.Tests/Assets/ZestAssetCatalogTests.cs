using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

public sealed class ZestAssetCatalogTests
{
    [Fact]
    public void UrlBuilder_builds_swa_and_passes_legacy()
    {
        var urls = new ZestAssetUrlBuilder();
        Assert.Equal(
            "/_content/Asm/admin/css/x.css?v=1.2.3",
            urls.BuildUrl("Asm", "admin/css/x.css", "1.2.3"));
        Assert.Equal(
            "/themes/default/theme.css?v=0.1.0",
            urls.BuildUrl("Asm", "/themes/default/theme.css", "0.1.0"));
        Assert.StartsWith("https://fonts.googleapis.com/", urls.BuildUrl("Asm", "https://fonts.googleapis.com/css2?x", "1.0.0"));
    }

    [Fact]
    public async Task Catalog_filters_surface_and_skips_admin_on_public()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Forms", "0.8.0",
            [
                new ZestAssetDocument { Path = "admin/css/a.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Admin, Order = 10 },
                new ZestAssetDocument { Path = "public/css/p.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Public, Order = 20 },
                new ZestAssetDocument { Path = "both/js/b.js", Kind = ZestAssetKind.Js, Surface = ZestAssetSurface.Both, Order = 5 }
            ])
        ]));
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0",
            [
                new ZestAssetDocument { Path = "public/css/callout.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Public, Order = 50 }
            ])
        ]));
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var catalog = sp.GetRequiredService<IZestAssetCatalog>();
        var publicAssets = await catalog.GetForSurfaceAsync(ZestAssetSurface.Public);
        var adminAssets = await catalog.GetForSurfaceAsync(ZestAssetSurface.Admin);

        Assert.DoesNotContain(publicAssets, a => a.Asset.Surface == ZestAssetSurface.Admin);
        Assert.Contains(publicAssets, a => a.Asset.Path == "public/css/p.css");
        Assert.Contains(publicAssets, a => a.Asset.Path == "both/js/b.js");
        Assert.Contains(publicAssets, a => a.Asset.Path == "public/css/callout.css");
        Assert.Equal(3, publicAssets.Count);

        Assert.Contains(adminAssets, a => a.Asset.Path == "admin/css/a.css");
        Assert.Contains(adminAssets, a => a.Asset.Path == "both/js/b.js");
        Assert.DoesNotContain(adminAssets, a => a.Asset.Path == "public/css/p.css");
        Assert.True(catalog.HasSurface(ZestAssetSurface.Public));
        Assert.True(catalog.HasSurface(ZestAssetSurface.Admin));
    }

    [Fact]
    public async Task Public_injector_does_not_emit_admin_css()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.X", "1.0.0",
            [
                new ZestAssetDocument { Path = "admin/css/secret.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Admin },
                new ZestAssetDocument { Path = "public/css/ok.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Public }
            ])
        ]));
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var html = await sp.GetRequiredService<IZestPublicAssetInjector>().RenderCssHtmlAsync();
        Assert.Contains("public/css/ok.css", html, StringComparison.Ordinal);
        Assert.DoesNotContain("admin/css/secret.css", html, StringComparison.Ordinal);
        Assert.Contains("data-zest-asset-source=\"module:Zest.X\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Admin_injector_emits_module_script_tags()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.X", "1.0.0",
            [
                new ZestAssetDocument { Path = "admin/js/x.js", Kind = ZestAssetKind.Js, Surface = ZestAssetSurface.Admin }
            ])
        ]));
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var html = await sp.GetRequiredService<IZestAdminAssetInjector>().RenderJsHtmlAsync();
        Assert.Contains("type=\"module\"", html, StringComparison.Ordinal);
        Assert.Contains("/_content/", html, StringComparison.Ordinal);
        Assert.Contains("admin/js/x.js", html, StringComparison.Ordinal);
    }

    private sealed class FakeFeatureRegistry(IReadOnlyList<IZestFeature> features) : IZestFeatureRegistry
    {
        public IReadOnlyList<IZestFeature> Features { get; } = features;
        public IZestFeature? GetFeature(string featureId) =>
            Features.FirstOrDefault(f => f.Manifest.Id == featureId);
        public ZestFeatureState GetState(string featureId) => ZestFeatureState.Activated;
        public bool IsActivated(string featureId) => true;
        public bool IsLive(string featureId) => true;
    }

    private sealed class FakeFeature(string id, string version, IReadOnlyList<ZestAssetDocument> assets) : IZestFeature
    {
        public ZestModuleManifest Manifest { get; } = new()
        {
            Id = id,
            Name = id,
            Version = version,
            Assets = assets
        };

        public void ConfigureServices(IServiceCollection services) { }
        public Task InstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task ActivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task DeactivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task UninstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakeWidgetRegistry(IReadOnlyList<IWidgetRenderingStrategy> strategies) : IWidgetStrategyRegistry
    {
        public IReadOnlyList<IWidgetRenderingStrategy> Strategies { get; } = strategies;
        public IReadOnlyList<string> Types => Strategies.Select(s => s.WidgetType).ToArray();
        public IWidgetRenderingStrategy? GetStrategy(string widgetType) =>
            Strategies.FirstOrDefault(s => s.WidgetType == widgetType);
    }

    private sealed class FakeWidgetStrategy(string id, string version, IReadOnlyList<ZestAssetDocument> assets)
        : IWidgetRenderingStrategy
    {
        public ZestWidgetManifest Manifest { get; } = new()
        {
            Id = id,
            Version = version,
            Label = id,
            Assets = assets
        };

        public string WidgetType => id;
        public string RenderHtml(string? configJson) => string.Empty;
    }
}
