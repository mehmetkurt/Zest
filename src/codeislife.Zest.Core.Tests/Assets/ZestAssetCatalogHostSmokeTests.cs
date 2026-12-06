using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

/// <summary>L2+L5 — catalog DI + Admin/Public inject wiring kaynak doğrulaması.</summary>
public sealed class ZestAssetCatalogHostSmokeTests
{
    [Fact]
    public void Admin_and_Public_register_asset_catalog()
    {
        var root = FindRepoRoot();
        var admin = File.ReadAllText(Path.Combine(root, "src", "codeislife.Zest.Web.Admin", "Program.cs"));
        var pub = File.ReadAllText(Path.Combine(root, "src", "codeislife.Zest.Web.Public", "Program.cs"));
        // CP8: Asset catalog AddZestPackageStack içinde
        Assert.Contains("AddZestPackageStack", admin, StringComparison.Ordinal);
        Assert.Contains("AddZestPackageStack", pub, StringComparison.Ordinal);
    }

    [Fact]
    public void Admin_layout_injects_admin_assets()
    {
        var layout = File.ReadAllText(Path.Combine(
            FindRepoRoot(),
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "Shared",
            "_AdminLayout.cshtml"));
        Assert.Contains("IZestAdminAssetInjector", layout, StringComparison.Ordinal);
        Assert.Contains("AdminAssets.RenderCssHtml", layout, StringComparison.Ordinal);
        Assert.Contains("AdminAssets.RenderJsHtml", layout, StringComparison.Ordinal);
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
