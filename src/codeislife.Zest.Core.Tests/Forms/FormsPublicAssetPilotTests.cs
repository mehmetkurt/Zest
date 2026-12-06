using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Forms;

/// <summary>M3 — Forms public CSS paket + catalog surface.</summary>
public sealed class FormsPublicAssetPilotTests
{
    [Fact]
    public void Manifest_declares_public_css_asset()
    {
        var manifest = new FormsFeature().Manifest;
        Assert.Equal("0.8.0", manifest.Version);
        Assert.Single(manifest.Assets);
        Assert.Equal("public/css/forms-public.css", manifest.Assets[0].Path);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
        Assert.Equal(ZestAssetSurface.Public, manifest.Assets[0].Surface);
    }

    [Fact]
    public async Task Catalog_exposes_forms_public_not_admin()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(typeof(FormsFeature).Assembly);
        services.AddZestAssetCatalog();
        await using var sp = services.BuildServiceProvider();

        var lifecycle = sp.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var publicAssets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Public);
        Assert.Contains(publicAssets, a =>
            a.SourceId == "Zest.Forms" &&
            a.Asset.Path == "public/css/forms-public.css");

        var adminAssets = await sp.GetRequiredService<IZestAssetCatalog>()
            .GetForSurfaceAsync(ZestAssetSurface.Admin);
        Assert.DoesNotContain(adminAssets, a => a.SourceId == "Zest.Forms");
    }

    [Fact]
    public void Package_ships_wwwroot_public_css()
    {
        var root = FindRepoRoot();
        var css = Path.Combine(
            root, "src", "Modules", "codeislife.Zest.Modules.Forms",
            "wwwroot", "public", "css", "forms-public.css");
        Assert.True(File.Exists(css), css);
        Assert.Contains(".zest-widget-quote-form", File.ReadAllText(css), StringComparison.Ordinal);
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
