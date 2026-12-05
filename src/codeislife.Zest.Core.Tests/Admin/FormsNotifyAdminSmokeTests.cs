using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Phase 8 madde 15 — Forms Notify Admin settings yüzeyi (madde 3 borcu).</summary>
public sealed class FormsNotifyAdminSmokeTests
{
    [Fact]
    public void Admin_exposes_forms_notify_settings_view_and_api()
    {
        var root = FindRepoRoot();
        var controller = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "SettingsController.cs");
        var view = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Settings", "FormsNotify.cshtml");
        var hub = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Settings", "Index.cshtml");
        var api = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Api", "AdminApiEndpoints.cs");
        var shell = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Admin", "ZestAdminShellMenuContributor.cs");

        Assert.True(File.Exists(controller));
        Assert.True(File.Exists(view));
        Assert.True(File.Exists(hub));
        Assert.True(File.Exists(api));
        Assert.True(File.Exists(shell));

        var settings = File.ReadAllText(controller);
        Assert.Contains("[HttpGet(\"forms-notify\")]", settings, StringComparison.Ordinal);
        Assert.Contains("SaveFormsNotify", settings, StringComparison.Ordinal);
        Assert.Contains("BuildFormsNotifyViewModel", settings, StringComparison.Ordinal);
        Assert.Contains("IZestFormsNotifySettings", settings, StringComparison.Ordinal);

        var page = File.ReadAllText(view);
        Assert.Contains("settings-forms-notify", page, StringComparison.Ordinal);
        Assert.Contains("Webhook URL", page, StringComparison.Ordinal);
        Assert.Contains("bildirim", page, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Gönderim kutusu", page, StringComparison.OrdinalIgnoreCase);

        var hubText = File.ReadAllText(hub);
        Assert.Contains("FlattenLinked", hubText, StringComparison.Ordinal);
        Assert.Contains("ZestAdminMenuSections.Settings", hubText, StringComparison.Ordinal);

        var endpoints = File.ReadAllText(api);
        Assert.Contains("MapGet(\"/forms-notify\"", endpoints, StringComparison.Ordinal);
        Assert.Contains("MapPut(\"/forms-notify\"", endpoints, StringComparison.Ordinal);

        var menu = File.ReadAllText(shell);
        Assert.Contains("shell.settings.forms-notify", menu, StringComparison.Ordinal);
        Assert.Contains("/admin/settings/forms-notify", menu, StringComparison.Ordinal);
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
