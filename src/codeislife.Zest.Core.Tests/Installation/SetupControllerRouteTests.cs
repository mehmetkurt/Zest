using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

/// <summary>
/// Razor <c>asp-action="Index"</c> bazen <c>/admin/setup/index</c> üretir;
/// POST yalnızca <c>""</c> ise ilk adım HTTP 405 verir.
/// </summary>
public sealed class SetupControllerRouteTests
{
    [Fact]
    public void Setup_controller_posts_root_and_index_and_form_targets_setup()
    {
        var root = FindRepoRoot();
        var controller = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "SetupController.cs"));
        var view = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Setup", "Index.cshtml"));

        Assert.Contains("[HttpPost(\"\")]", controller, StringComparison.Ordinal);
        Assert.Contains("[HttpPost(\"index\")]", controller, StringComparison.Ordinal);
        Assert.Contains("action=\"/admin/setup\"", view, StringComparison.Ordinal);
        Assert.DoesNotContain("asp-action=\"Index\"", view, StringComparison.Ordinal);
        Assert.Contains("Bu adımda", view, StringComparison.Ordinal);
        Assert.DoesNotContain("Phase 9", view, StringComparison.Ordinal);
        Assert.DoesNotContain("Gate:", view, StringComparison.Ordinal);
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

        throw new InvalidOperationException("Repo kökü bulunamadı (codeislife.Zest.slnx).");
    }
}
