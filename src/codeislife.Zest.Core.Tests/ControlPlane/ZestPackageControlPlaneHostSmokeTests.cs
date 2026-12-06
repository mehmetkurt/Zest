using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestPackageControlPlaneHostSmokeTests
{
    [Fact]
    public void Admin_and_Public_wire_AddZestPackageControlPlane()
    {
        var root = FindRepoRoot();
        var admin = File.ReadAllText(Path.Combine(root, "src", "codeislife.Zest.Web.Admin", "Program.cs"));
        var pub = File.ReadAllText(Path.Combine(root, "src", "codeislife.Zest.Web.Public", "Program.cs"));

        Assert.Contains("AddZestPackageStack", admin, StringComparison.Ordinal);
        Assert.Contains("AddZestPackageStack", pub, StringComparison.Ordinal);
        // Dinamik keşif — sabit typeof listesi / Shared Link yok
        Assert.DoesNotContain("ZestStandardPackageAssemblies", admin, StringComparison.Ordinal);
        Assert.DoesNotContain("ZestStandardPackageAssemblies", pub, StringComparison.Ordinal);
        Assert.Contains("builder.Environment", admin, StringComparison.Ordinal);
        Assert.Contains("builder.Environment", pub, StringComparison.Ordinal);
        Assert.Contains("UseZestPackageControlPlane", admin, StringComparison.Ordinal);
        Assert.Contains("UseZestPackageControlPlane", pub, StringComparison.Ordinal);
        Assert.Contains("/health/ready", admin, StringComparison.Ordinal);
        Assert.Contains("/health/ready", pub, StringComparison.Ordinal);
        Assert.Contains("/health/live", admin, StringComparison.Ordinal);
        Assert.Contains("/health/live", pub, StringComparison.Ordinal);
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
