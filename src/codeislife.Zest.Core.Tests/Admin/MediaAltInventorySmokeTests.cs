using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Phase 8 madde 8 — alt envanter Admin yüzey sözleşmesi.</summary>
public sealed class MediaAltInventorySmokeTests
{
    [Fact]
    public void Admin_media_surface_exposes_alt_inventory_and_publish_guard()
    {
        var root = FindRepoRoot();
        var mediaController = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "MediaController.cs");
        var pagesController = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "PagesController.cs");
        var guard = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Media", "MediaAltPublishGuard.cs");
        var mediaIndex = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Media", "Index.cshtml");
        var options = Path.Combine(
            root, "src", "codeislife.Zest.Core", "Media", "ZestMediaOptions.cs");

        Assert.True(File.Exists(mediaController));
        Assert.True(File.Exists(pagesController));
        Assert.True(File.Exists(guard));
        Assert.True(File.Exists(mediaIndex));

        Assert.Contains("altMissing", File.ReadAllText(mediaController), StringComparison.Ordinal);
        Assert.Contains("IMediaAltInventory", File.ReadAllText(mediaController), StringComparison.Ordinal);
        Assert.Contains("MediaAltPublishGuard", File.ReadAllText(pagesController), StringComparison.Ordinal);
        Assert.Contains("BlockPublishOnMissingAlt", File.ReadAllText(options), StringComparison.Ordinal);
        Assert.Contains("altMissing=1", File.ReadAllText(mediaIndex), StringComparison.Ordinal);
        Assert.Contains("/alt-missing", File.ReadAllText(
            Path.Combine(root, "src", "codeislife.Zest.Web.Admin", "Api", "AdminApiEndpoints.cs")), StringComparison.Ordinal);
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
