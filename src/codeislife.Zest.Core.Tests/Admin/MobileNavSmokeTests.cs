using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>
/// Faz F — mobile sidebar drawer sözleşmesi (ClientApp + layout hooks).
/// </summary>
public sealed class MobileNavSmokeTests
{
    [Fact]
    public void Admin_clientapp_includes_mobile_nav_module()
    {
        var root = FindRepoRoot();
        var mobileNav = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "mobile-nav.ts");
        var adminCore = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "admin-core.ts");
        var shellScss = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "styles",
            "components",
            "_shell.scss");
        var layout = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "Shared",
            "_AdminLayout.cshtml");

        Assert.True(File.Exists(mobileNav), $"Eksik: {mobileNav}");
        Assert.True(File.Exists(adminCore), $"Eksik: {adminCore}");
        Assert.True(File.Exists(shellScss), $"Eksik: {shellScss}");
        Assert.True(File.Exists(layout), $"Eksik: {layout}");

        var core = File.ReadAllText(adminCore);
        Assert.Contains("initMobileNav", core, StringComparison.Ordinal);
        Assert.Contains("initHelpPanel", core, StringComparison.Ordinal);

        var nav = File.ReadAllText(mobileNav);
        Assert.Contains("data-zest-nav-panel", nav, StringComparison.Ordinal);
        Assert.Contains("zest:nav-opened", nav, StringComparison.Ordinal);
        Assert.Contains("zest:help-opened", nav, StringComparison.Ordinal);
        Assert.Contains("max-width: 960px", nav, StringComparison.Ordinal);

        var scss = File.ReadAllText(shellScss);
        Assert.Contains("zest-nav-is-open", scss, StringComparison.Ordinal);
        Assert.Contains("max-width: 960px", scss, StringComparison.Ordinal);
        Assert.Contains("zest-nav-backdrop", scss, StringComparison.Ordinal);

        var razor = File.ReadAllText(layout);
        Assert.Contains("data-zest-nav-open", razor, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-panel", razor, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-backdrop", razor, StringComparison.Ordinal);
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
