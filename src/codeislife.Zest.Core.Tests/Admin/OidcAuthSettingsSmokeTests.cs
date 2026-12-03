using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Phase 8 madde 9 — Auth teşhis Admin yüzeyi.</summary>
public sealed class OidcAuthSettingsSmokeTests
{
    [Fact]
    public void Admin_exposes_auth_settings_and_claim_mapping_examples()
    {
        var root = FindRepoRoot();
        var controller = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "SettingsController.cs");
        var view = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Settings", "Auth.cshtml");
        var examples = Path.Combine(
            root, "src", "codeislife.Zest.Core", "Auth", "ZestClaimMappingExamples.cs");
        var api = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Api", "AdminApiEndpoints.cs");
        var users = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Users", "Index.cshtml");

        Assert.True(File.Exists(controller));
        Assert.True(File.Exists(view));
        Assert.True(File.Exists(examples));

        var settings = File.ReadAllText(controller);
        Assert.Contains("BuildAuthViewModel", settings, StringComparison.Ordinal);
        Assert.Contains("AuthProbe", settings, StringComparison.Ordinal);
        Assert.Contains("UsersWritePolicy", settings, StringComparison.Ordinal);

        Assert.Contains("ClaimMappings", File.ReadAllText(view), StringComparison.Ordinal);
        Assert.Contains("/settings/auth", File.ReadAllText(api), StringComparison.Ordinal);
        Assert.Contains("Yazma kapalı", File.ReadAllText(users), StringComparison.Ordinal);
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
