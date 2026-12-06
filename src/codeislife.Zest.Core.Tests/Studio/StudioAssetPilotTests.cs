using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Studio;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

/// <summary>M7 — Page Studio admin CSS/JS paket + catalog surface + RCL hub.</summary>
public sealed class StudioAssetPilotTests
{
    [Fact]
    public void Manifest_declares_admin_assets()
    {
        var manifest = new StudioFeature().Manifest;
        Assert.Equal("0.2.1", manifest.Version);
        Assert.Equal(2, manifest.Assets.Count);
        Assert.Contains(manifest.Assets, a =>
            a.Path == "admin/css/studio.css" &&
            a.Kind == ZestAssetKind.Css &&
            a.Surface == ZestAssetSurface.Admin);
        Assert.Contains(manifest.Assets, a =>
            a.Path == "admin/js/studio-shell.js" &&
            a.Kind == ZestAssetKind.Js &&
            a.Surface == ZestAssetSurface.Admin);
    }

    [Fact]
    public async Task Catalog_exposes_studio_admin_assets_when_activated()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(StudioFeature).Assembly);
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var lifecycle = sp.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var assets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Admin);
        Assert.Contains(assets, a =>
            a.SourceId == "Zest.Studio" &&
            a.Asset.Path == "admin/css/studio.css" &&
            a.Url.Contains("/_content/", StringComparison.Ordinal));

        var publicAssets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Public);
        Assert.DoesNotContain(publicAssets, a => a.SourceId == "Zest.Studio");
    }

    [Fact]
    public void Package_ships_wwwroot_admin_dist_and_rcl_hub()
    {
        var root = FindRepoRoot();
        var css = Path.Combine(root, "src", "Modules", "codeislife.Zest.Modules.Studio", "wwwroot", "admin", "css", "studio.css");
        var js = Path.Combine(root, "src", "Modules", "codeislife.Zest.Modules.Studio", "wwwroot", "admin", "js", "studio-shell.js");
        var hub = Path.Combine(root, "src", "Modules", "codeislife.Zest.Modules.Studio", "Areas", "Admin", "Views", "Studio", "Index.cshtml");
        var hostHub = Path.Combine(root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Studio", "Index.cshtml");
        Assert.True(File.Exists(css), css);
        Assert.True(File.Exists(js), js);
        Assert.True(File.Exists(hub), hub);
        Assert.False(File.Exists(hostHub), "Host Studio hub view orphan olmamalı");
        var cssText = File.ReadAllText(css);
        var jsText = File.ReadAllText(js);
        Assert.Contains(".zest-studio", cssText, StringComparison.Ordinal);
        Assert.Contains(".zest-canvas-mount", cssText, StringComparison.Ordinal);
        Assert.Contains("zest-studio-immersive", cssText, StringComparison.Ordinal);
        Assert.Contains("zest-canvas-mount--immersive", cssText, StringComparison.Ordinal);
        Assert.Contains("initStudioShell", jsText, StringComparison.Ordinal);
        Assert.Contains("data-immersive", jsText, StringComparison.Ordinal);
    }

    [Fact]
    public void Feature_registers_mvc_part_when_manager_present()
    {
        var services = new ServiceCollection();
        services.AddControllersWithViews();
        Assert.True(services.AddZestFeatureMvcPart(typeof(StudioFeature).Assembly));
        Assert.False(services.AddZestFeatureMvcPart(typeof(StudioFeature).Assembly));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "codeislife.Zest.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
