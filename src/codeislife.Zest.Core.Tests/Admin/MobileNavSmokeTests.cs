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
        var shared = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "Shared");
        var layout = Path.Combine(shared, "_AdminLayout.cshtml");
        var sidebar = Path.Combine(shared, "_AdminSidebar.cshtml");
        var header = Path.Combine(shared, "_AdminHeader.cshtml");

        Assert.True(File.Exists(mobileNav), $"Eksik: {mobileNav}");
        Assert.True(File.Exists(adminCore), $"Eksik: {adminCore}");
        Assert.True(File.Exists(shellScss), $"Eksik: {shellScss}");
        Assert.True(File.Exists(layout), $"Eksik: {layout}");
        Assert.True(File.Exists(sidebar), $"Eksik: {sidebar}");
        Assert.True(File.Exists(header), $"Eksik: {header}");

        var core = File.ReadAllText(adminCore);
        Assert.Contains("initMobileNav", core, StringComparison.Ordinal);
        Assert.Contains("initHelpPanel", core, StringComparison.Ordinal);
        Assert.Contains("initNavMenu", core, StringComparison.Ordinal);

        var navMenu = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "nav-menu.ts");
        Assert.True(File.Exists(navMenu), $"Eksik: {navMenu}");
        var nested = File.ReadAllText(navMenu);
        Assert.Contains("data-zest-nav-toggle", nested, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-ready", nested, StringComparison.Ordinal);
        Assert.Contains("is-open", nested, StringComparison.Ordinal);

        var nav = File.ReadAllText(mobileNav);
        Assert.Contains("data-zest-nav-panel", nav, StringComparison.Ordinal);
        Assert.Contains("zest:nav-opened", nav, StringComparison.Ordinal);
        Assert.Contains("zest:help-opened", nav, StringComparison.Ordinal);
        Assert.Contains("max-width: 960px", nav, StringComparison.Ordinal);
        Assert.Contains("zest-nav-scroll-lock", nav, StringComparison.Ordinal);
        Assert.Contains("Tab", nav, StringComparison.Ordinal);
        Assert.Contains("inert", nav, StringComparison.Ordinal);

        var scss = File.ReadAllText(shellScss);
        Assert.Contains("zest-nav-is-open", scss, StringComparison.Ordinal);
        Assert.Contains("max-width: 960px", scss, StringComparison.Ordinal);
        Assert.Contains("zest-nav-backdrop", scss, StringComparison.Ordinal);
        Assert.Contains("position: sticky", scss, StringComparison.Ordinal);
        Assert.Contains("zest-nav-micon", scss, StringComparison.Ordinal);
        Assert.Contains("zest-nav-item--has-children", scss, StringComparison.Ordinal);
        Assert.Contains("zest-nav-chevron", scss, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-ready", scss, StringComparison.Ordinal);
        Assert.Contains("scrollbar-width: thin", scss, StringComparison.Ordinal);
        Assert.Contains("overscroll-behavior: contain", scss, StringComparison.Ordinal);
        Assert.Contains("100dvh", scss, StringComparison.Ordinal);
        Assert.Contains("zest-safe-top", scss, StringComparison.Ordinal);
        Assert.Contains("zest-color-gold-tint", scss, StringComparison.Ordinal);
        Assert.Contains("zest-color-header-glass", scss, StringComparison.Ordinal);

        var tokensScss = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "styles",
            "catalog",
            "_tokens.scss");
        Assert.True(File.Exists(tokensScss), $"Eksik: {tokensScss}");
        var tokens = File.ReadAllText(tokensScss);
        Assert.Contains("safe-area-inset-top", tokens, StringComparison.Ordinal);

        var twCss = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "styles",
            "tailwind.css");
        Assert.True(File.Exists(twCss), $"Eksik: {twCss}");
        var tw = File.ReadAllText(twCss);
        Assert.Contains("@source", tw, StringComparison.Ordinal);
        Assert.Contains("Areas/Admin/Views", tw, StringComparison.Ordinal);

        var coreImport = File.ReadAllText(adminCore);
        Assert.Contains("tailwind.css", coreImport, StringComparison.Ordinal);
        Assert.Contains("admin.scss", coreImport, StringComparison.Ordinal);

        var layoutRazor = File.ReadAllText(layout);
        Assert.Contains("_AdminSidebar", layoutRazor, StringComparison.Ordinal);
        Assert.Contains("_AdminHeader", layoutRazor, StringComparison.Ordinal);
        Assert.Contains("_AdminFooter", layoutRazor, StringComparison.Ordinal);
        Assert.Contains("_AdminPageHeader", layoutRazor, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-backdrop", layoutRazor, StringComparison.Ordinal);
        Assert.Contains("viewport-fit=cover", layoutRazor, StringComparison.Ordinal);

        var nestedScroll = File.ReadAllText(navMenu);
        Assert.Contains("scrollIntoView", nestedScroll, StringComparison.Ordinal);

        var sidebarRazor = File.ReadAllText(sidebar);
        Assert.Contains("data-zest-nav-panel", sidebarRazor, StringComparison.Ordinal);
        Assert.Contains("zest-sidebar-chrome", sidebarRazor, StringComparison.Ordinal);
        Assert.Contains("zest-sidebar-user", sidebarRazor, StringComparison.Ordinal);

        var headerRazor = File.ReadAllText(header);
        Assert.Contains("data-zest-nav-open", headerRazor, StringComparison.Ordinal);

        var menuNode = Path.Combine(shared, "_AdminMenuNode.cshtml");
        Assert.True(File.Exists(menuNode), $"Eksik: {menuNode}");
        var menuRazor = File.ReadAllText(menuNode);
        Assert.Contains("zest-nav-micon", menuRazor, StringComparison.Ordinal);
        Assert.Contains("zest-nav-mtext", menuRazor, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-item", menuRazor, StringComparison.Ordinal);
        Assert.Contains("data-zest-nav-toggle", menuRazor, StringComparison.Ordinal);
        Assert.Contains("zest-nav-item--has-children", menuRazor, StringComparison.Ordinal);
        Assert.Contains("IsActiveBranch", menuRazor, StringComparison.Ordinal);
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
