using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Faz D — tek katalog yüzeyi: schema birincil, tip-özel thin redirect.</summary>
public sealed class SingleCatalogSurfaceSmokeTests
{
    [Fact]
    public void Type_specific_controllers_are_thin_redirects()
    {
        var root = FindRepoRoot();
        foreach (var name in new[]
                 {
                     "ProductsController.cs",
                     "ProductCategoriesController.cs",
                     "ProjectsController.cs",
                     "ArticlesController.cs"
                 })
        {
            var path = Path.Combine(
                root,
                "src",
                "codeislife.Zest.Web.Admin",
                "Areas",
                "Admin",
                "Controllers",
                name);
            Assert.True(File.Exists(path), $"Eksik: {path}");
            var src = File.ReadAllText(path);
            Assert.Contains("RedirectPermanent", src, StringComparison.Ordinal);
            Assert.Contains("/admin/catalog/", src, StringComparison.Ordinal);
            Assert.DoesNotContain("ICatalogStore", src, StringComparison.Ordinal);
            Assert.DoesNotContain("CreateAsync", src, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Type_specific_views_are_removed()
    {
        var root = FindRepoRoot();
        var viewsRoot = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views");
        foreach (var folder in new[] { "Products", "ProductCategories", "Projects", "Articles" })
        {
            Assert.False(
                Directory.Exists(Path.Combine(viewsRoot, folder)),
                $"Tip-özel view klasörü kaldırılmalıydı: {folder}");
        }

        Assert.True(Directory.Exists(Path.Combine(viewsRoot, "CatalogAdmin")));
    }

    [Fact]
    public void Contents_menu_points_at_schema_catalog_paths()
    {
        var root = FindRepoRoot();
        var manifest = File.ReadAllText(Path.Combine(
            root, "src", "Modules", "codeislife.Zest.Modules.Contents", "zest.module.json"));
        Assert.Contains("\"href\": \"/admin/catalog/product\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"href\": \"/admin/catalog/product-category\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"href\": \"/admin/catalog/project\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"href\": \"/admin/catalog/article\"", manifest, StringComparison.Ordinal);
        Assert.DoesNotContain("\"href\": \"/admin/products\"", manifest, StringComparison.Ordinal);
        Assert.DoesNotContain("\"href\": \"/admin/productcategories\"", manifest, StringComparison.Ordinal);
    }

    [Fact]
    public void Content_types_index_marks_catalog_as_primary()
    {
        var root = FindRepoRoot();
        var ctIndex = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "ContentTypes", "Index.cshtml"));
        Assert.Contains(">Katalog<", ctIndex, StringComparison.Ordinal);
        Assert.Contains("/admin/catalog/", ctIndex, StringComparison.Ordinal);
        Assert.Contains("birincil", ctIndex, StringComparison.OrdinalIgnoreCase);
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
