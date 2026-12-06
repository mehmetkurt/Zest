using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Faz E — katalog Admin MVC host’tan Contents Feature’a taşındı.</summary>
public sealed class CatalogFeatureMoveSmokeTests
{
    [Fact]
    public void Host_no_longer_owns_catalog_or_type_specific_controllers()
    {
        var root = FindRepoRoot();
        var hostControllers = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers");
        foreach (var name in new[]
                 {
                     "CatalogAdminController.cs",
                     "ProductsController.cs",
                     "ProductCategoriesController.cs",
                     "ProjectsController.cs",
                     "ArticlesController.cs"
                 })
        {
            Assert.False(
                File.Exists(Path.Combine(hostControllers, name)),
                $"Host’ta kalmamalı: {name}");
        }
    }

    [Fact]
    public void Contents_feature_registers_admin_mvc_application_part()
    {
        var root = FindRepoRoot();
        var feature = File.ReadAllText(Path.Combine(
            root, "src", "Modules", "codeislife.Zest.Modules.Contents", "ContentsFeature.cs"));
        Assert.Contains("AddZestFeatureMvcPart", feature, StringComparison.Ordinal);
        Assert.DoesNotContain("TryRegisterAdminMvcPart", feature, StringComparison.Ordinal);
        Assert.DoesNotContain("ApplicationPartManager", feature, StringComparison.Ordinal);
    }

    [Fact]
    public void Contents_is_razor_mvc_feature_package()
    {
        var root = FindRepoRoot();
        var csproj = File.ReadAllText(Path.Combine(
            root,
            "src",
            "Modules",
            "codeislife.Zest.Modules.Contents",
            "codeislife.Zest.Modules.Contents.csproj"));
        Assert.Contains("Microsoft.NET.Sdk.Razor", csproj, StringComparison.Ordinal);
        Assert.Contains("AddRazorSupportForMvc", csproj, StringComparison.Ordinal);
        Assert.Contains("Microsoft.AspNetCore.App", csproj, StringComparison.Ordinal);

        var manifest = File.ReadAllText(Path.Combine(
            root, "src", "Modules", "codeislife.Zest.Modules.Contents", "zest.module.json"));
        Assert.Contains("\"version\": \"0.5.0\"", manifest, StringComparison.Ordinal);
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
