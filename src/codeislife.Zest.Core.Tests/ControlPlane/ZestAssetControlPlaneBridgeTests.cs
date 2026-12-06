using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestAssetControlPlaneBridgeTests
{
    [Fact]
    public async Task Catalog_uses_control_plane_active_packages_and_warmup()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Forms", "0.8.0",
            [
                new ZestAssetDocument
                {
                    Path = "admin/css/a.css",
                    Kind = ZestAssetKind.Css,
                    Surface = ZestAssetSurface.Admin,
                    Order = 10
                },
                new ZestAssetDocument
                {
                    Path = "public/css/p.css",
                    Kind = ZestAssetKind.Css,
                    Surface = ZestAssetSurface.Public,
                    Order = 20
                }
            ], activated: true),
            new FakeFeature("Zest.Inactive", "0.1.0",
            [
                new ZestAssetDocument
                {
                    Path = "public/css/hidden.css",
                    Kind = ZestAssetKind.Css,
                    Surface = ZestAssetSurface.Public
                }
            ], activated: false)
        ]));
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0",
            [
                new ZestAssetDocument
                {
                    Path = "public/css/callout.css",
                    Kind = ZestAssetKind.Css,
                    Surface = ZestAssetSurface.Public,
                    Order = 50
                }
            ])
        ]));
        services.AddZestAssetCatalog();
        services.AddZestPackageControlPlane();
        await using var sp = services.BuildServiceProvider();

        var catalog = sp.GetRequiredService<IZestAssetCatalog>();
        var publicAssets = await catalog.GetForSurfaceAsync(ZestAssetSurface.Public);
        var warmup = await catalog.GetWarmupUrlsAsync(ZestAssetSurface.Public);

        Assert.Contains(publicAssets, a => a.Asset.Path == "public/css/p.css");
        Assert.Contains(publicAssets, a => a.Asset.Path == "public/css/callout.css");
        Assert.DoesNotContain(publicAssets, a => a.Asset.Path == "public/css/hidden.css");
        Assert.DoesNotContain(publicAssets, a => a.Asset.Surface == ZestAssetSurface.Admin);
        Assert.NotEmpty(warmup);
        Assert.All(warmup, u => Assert.Contains("/_content/", u, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Readiness_ok_when_not_draining()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Contents", "0.5.0", [], activated: true)
        ]));
        services.AddZestAssetCatalog();
        services.AddZestPackageControlPlane();
        // Birim test: persistence yok — DB ping kapalı (CPH-R1)
        services.Configure<ZestReadinessOptions>(o =>
        {
            o.RequireDbPing = false;
            o.WarmupHttpGet = false;
        });
        await using var sp = services.BuildServiceProvider();

        var probe = sp.GetRequiredService<IZestReadinessProbe>();
        var result = await probe.CheckAsync();

        Assert.True(result.Ready);
        Assert.Contains(result.Messages, m => m.Contains("Readiness OK", StringComparison.Ordinal));
    }

    private sealed class FakeFeatureRegistry(IReadOnlyList<FakeFeature> features) : IZestFeatureRegistry
    {
        public IReadOnlyList<IZestFeature> Features { get; } = features;

        public IZestFeature? GetFeature(string featureId) =>
            Features.FirstOrDefault(f =>
                string.Equals(f.Manifest.Id, featureId, StringComparison.OrdinalIgnoreCase));

        public ZestFeatureState GetState(string featureId) =>
            ((FakeFeature)GetFeature(featureId)!).State;

        public bool IsActivated(string featureId) =>
            GetState(featureId) == ZestFeatureState.Activated;

        public bool IsLive(string featureId) =>
            GetState(featureId) is ZestFeatureState.Activated or ZestFeatureState.Draining;
    }

    private sealed class FakeFeature(
        string id,
        string version,
        IReadOnlyList<ZestAssetDocument> assets,
        bool activated) : IZestFeature
    {
        public ZestFeatureState State { get; } =
            activated ? ZestFeatureState.Activated : ZestFeatureState.Installed;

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
            Strategies.FirstOrDefault(s =>
                string.Equals(s.WidgetType, widgetType, StringComparison.OrdinalIgnoreCase));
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
