using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

/// <summary>L3 — Admin/Public host SWA wiring + Public sızıntı filtresi kaynak doğrulaması.</summary>
public sealed class ZestStaticWebAssetHostSmokeTests
{
    [Fact]
    public void Admin_Program_maps_zest_static_assets()
    {
        var text = File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "codeislife.Zest.Web.Admin", "Program.cs"));
        Assert.Contains("MapZestStaticAssets", text, StringComparison.Ordinal);
        Assert.Contains("UseStaticFiles", text, StringComparison.Ordinal);
        Assert.DoesNotContain("UseZestPublicAdminAssetBlock", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Public_Program_blocks_admin_swa_and_maps_static_assets()
    {
        var text = File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "codeislife.Zest.Web.Public", "Program.cs"));
        Assert.Contains("UseZestPublicAdminAssetBlock", text, StringComparison.Ordinal);
        Assert.Contains("MapZestStaticAssets", text, StringComparison.Ordinal);
        Assert.Contains("UseStaticFiles", text, StringComparison.Ordinal);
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

        throw new InvalidOperationException("Repo kökü (codeislife.Zest.slnx) bulunamadı.");
    }
}
