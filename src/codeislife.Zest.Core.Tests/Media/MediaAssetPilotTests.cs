using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Media;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

/// <summary>M2 — Media admin CSS/JS paket + catalog surface.</summary>
public sealed class MediaAssetPilotTests
{
    [Fact]
    public void Manifest_declares_admin_assets()
    {
        var manifest = new MediaFeature().Manifest;
        Assert.Equal("0.6.0", manifest.Version);
        Assert.Equal(2, manifest.Assets.Count);
        Assert.Contains(manifest.Assets, a =>
            a.Path == "admin/css/media.css" &&
            a.Kind == ZestAssetKind.Css &&
            a.Surface == ZestAssetSurface.Admin);
        Assert.Contains(manifest.Assets, a =>
            a.Path == "admin/js/media-picker.js" &&
            a.Kind == ZestAssetKind.Js &&
            a.Surface == ZestAssetSurface.Admin);
    }

    [Fact]
    public async Task Catalog_exposes_media_admin_assets_when_activated()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(typeof(MediaFeature).Assembly);
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var lifecycle = sp.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var assets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Admin);
        Assert.Contains(assets, a =>
            a.SourceId == "Zest.Media" &&
            a.Asset.Path == "admin/css/media.css" &&
            a.Url.Contains("/_content/", StringComparison.Ordinal));

        var publicAssets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Public);
        Assert.DoesNotContain(publicAssets, a => a.SourceId == "Zest.Media");
    }

    [Fact]
    public void Package_ships_wwwroot_admin_dist()
    {
        var root = FindRepoRoot();
        var css = Path.Combine(root, "src", "Modules", "codeislife.Zest.Modules.Media", "wwwroot", "admin", "css", "media.css");
        var js = Path.Combine(root, "src", "Modules", "codeislife.Zest.Modules.Media", "wwwroot", "admin", "js", "media-picker.js");
        Assert.True(File.Exists(css), css);
        Assert.True(File.Exists(js), js);
        Assert.Contains(".zest-media", File.ReadAllText(css), StringComparison.Ordinal);
        Assert.Contains("initMediaPicker", File.ReadAllText(js), StringComparison.Ordinal);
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
