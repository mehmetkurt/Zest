using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestPackageControlPlaneTests
{
    [Fact]
    public void Catalog_unifies_module_widget_theme()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Contents", "0.5.0", ZestModuleKind.Base,
            [
                new ZestAssetDocument { Path = "admin/css/c.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Admin }
            ], dependencies: ["Zest.Media"])
        ], states: new Dictionary<string, ZestFeatureState>(StringComparer.OrdinalIgnoreCase)
        {
            ["Zest.Contents"] = ZestFeatureState.Activated
        }));
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0",
            [
                new ZestAssetDocument { Path = "public/css/callout.css", Kind = ZestAssetKind.Css, Surface = ZestAssetSurface.Public }
            ])
        ]));
        services.AddSingleton<IZestThemeRegistry>(new FakeThemeRegistry(
        [
            new FakeTheme("Zest.Theme.Default", "0.3.0")
        ], activeId: "Zest.Theme.Default"));
        services.AddZestPackageControlPlane();
        using var sp = services.BuildServiceProvider();

        var plane = sp.GetRequiredService<IZestPackageControlPlane>();
        var catalog = sp.GetRequiredService<IZestPackageCatalog>();

        Assert.Same(plane, catalog);
        Assert.Equal(3, plane.Packages.Count);

        var module = plane.Get("Zest.Contents");
        Assert.NotNull(module);
        Assert.Equal(ZestPackageKind.Module, module.Kind);
        Assert.Equal("0.5.0", module.Version);
        Assert.Equal(ZestModuleKind.Base, module.ModuleKind);
        Assert.Contains("Zest.Media", module.Dependencies);
        Assert.Single(module.Assets);

        var widget = plane.GetByKind(ZestPackageKind.Widget).Single();
        Assert.Equal("callout", widget.Id);
        Assert.Equal("callout", widget.DisplayName);
        Assert.Null(widget.ModuleKind);

        var theme = plane.GetByKind(ZestPackageKind.Theme).Single();
        Assert.Equal("Zest.Theme.Default", theme.Id);
        Assert.Equal(ZestPackageKind.Theme, theme.Kind);
    }

    [Fact]
    public void Registry_reports_active_state_and_enablement()
    {
        var enablement = new FakeEnablementStore();
        enablement.SetEnabled("callout", false);

        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Contents", "0.5.0", ZestModuleKind.Base, []),
            new FakeFeature("Zest.Media", "0.6.0", ZestModuleKind.Base, [])
        ], states: new Dictionary<string, ZestFeatureState>(StringComparer.OrdinalIgnoreCase)
        {
            ["Zest.Contents"] = ZestFeatureState.Activated,
            ["Zest.Media"] = ZestFeatureState.Installed
        }));
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0", []),
            new FakeWidgetStrategy("hero-slideshow", "0.1.0", [])
        ]));
        services.AddSingleton<IWidgetEnablementStore>(enablement);
        services.AddSingleton<IZestThemeRegistry>(new FakeThemeRegistry(
        [
            new FakeTheme("Zest.Theme.Default", "0.3.0"),
            new FakeTheme("Zest.Theme.Harbor", "0.2.0")
        ], activeId: "Zest.Theme.Harbor"));
        services.AddZestPackageControlPlane();
        using var sp = services.BuildServiceProvider();

        var plane = sp.GetRequiredService<IZestPackageControlPlane>();

        Assert.True(plane.IsActive("Zest.Contents"));
        Assert.False(plane.IsActive("Zest.Media"));
        Assert.Equal(ZestFeatureState.Activated, plane.GetModuleState("Zest.Contents"));
        Assert.Equal(ZestFeatureState.Installed, plane.GetModuleState("Zest.Media"));
        Assert.False(plane.IsDraining("Zest.Contents"));
        Assert.Null(plane.GetModuleState("callout"));
        Assert.Equal("0.5.0", plane.ActiveVersion("Zest.Contents"));

        Assert.False(plane.IsWidgetEnabled("callout"));
        Assert.False(plane.IsActive("callout"));
        Assert.True(plane.IsWidgetEnabled("hero-slideshow"));
        Assert.True(plane.IsActive("hero-slideshow"));

        Assert.True(plane.IsActive("Zest.Theme.Harbor"));
        Assert.False(plane.IsActive("Zest.Theme.Default"));
        Assert.False(plane.IsActive("missing"));
    }

    [Fact]
    public void Empty_registries_yield_empty_catalog()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        using var sp = services.BuildServiceProvider();

        var plane = sp.GetRequiredService<IZestPackageControlPlane>();
        Assert.Empty(plane.Packages);
        Assert.Null(plane.Get("x"));
        Assert.False(plane.IsActive("x"));
        Assert.False(plane.IsWidgetEnabled("x"));
    }

    [Fact]
    public void Widget_without_enablement_store_defaults_enabled()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0", [])
        ]));
        services.AddZestPackageControlPlane();
        using var sp = services.BuildServiceProvider();

        var plane = sp.GetRequiredService<IZestPackageControlPlane>();
        Assert.True(plane.IsWidgetEnabled("callout"));
        Assert.True(plane.IsActive("callout"));
    }

    private sealed class FakeFeatureRegistry(
        IReadOnlyList<IZestFeature> features,
        IReadOnlyDictionary<string, ZestFeatureState> states) : IZestFeatureRegistry
    {
        public IReadOnlyList<IZestFeature> Features { get; } = features;

        public IZestFeature? GetFeature(string featureId) =>
            Features.FirstOrDefault(f =>
                string.Equals(f.Manifest.Id, featureId, StringComparison.OrdinalIgnoreCase));

        public ZestFeatureState GetState(string featureId) => states[featureId];

        public bool IsActivated(string featureId) =>
            GetState(featureId) == ZestFeatureState.Activated;

        public bool IsLive(string featureId)
        {
            var state = GetState(featureId);
            return state is ZestFeatureState.Activated or ZestFeatureState.Draining;
        }
    }

    private sealed class FakeFeature(
        string id,
        string version,
        ZestModuleKind kind,
        IReadOnlyList<ZestAssetDocument> assets,
        IReadOnlyList<string>? dependencies = null) : IZestFeature
    {
        public ZestModuleManifest Manifest { get; } = new()
        {
            Id = id,
            Name = id,
            Version = version,
            Kind = kind switch
            {
                ZestModuleKind.Payment => ZestModuleKinds.Payment,
                ZestModuleKind.Widget => ZestModuleKinds.Widget,
                _ => ZestModuleKinds.Base
            },
            Assets = assets,
            Dependencies = dependencies ?? []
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

    private sealed class FakeThemeRegistry(IReadOnlyList<IZestTheme> themes, string activeId) : IZestThemeRegistry
    {
        private string _activeId = activeId;

        public IReadOnlyList<IZestTheme> Themes { get; } = themes;
        public string ActiveThemeId => _activeId;

        public IZestTheme? GetTheme(string themeId) =>
            Themes.FirstOrDefault(t =>
                string.Equals(t.Manifest.Id, themeId, StringComparison.OrdinalIgnoreCase));

        public IZestTheme GetActiveTheme() =>
            GetTheme(_activeId) ?? throw new InvalidOperationException("active theme missing");

        public void SetActive(string themeId) => _activeId = themeId;
    }

    private sealed class FakeTheme(string id, string version) : IZestTheme
    {
        public ZestThemeManifest Manifest { get; } = new()
        {
            Id = id,
            Name = id,
            Version = version
        };
    }

    private sealed class FakeEnablementStore : IWidgetEnablementStore
    {
        private readonly HashSet<string> _disabled = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyCollection<string> DisabledTypes => _disabled;

        public bool IsEnabled(string widgetType) => !_disabled.Contains(widgetType);

        public void SetEnabled(string widgetType, bool enabled)
        {
            if (enabled)
                _disabled.Remove(widgetType);
            else
                _disabled.Add(widgetType);
        }
    }
}
