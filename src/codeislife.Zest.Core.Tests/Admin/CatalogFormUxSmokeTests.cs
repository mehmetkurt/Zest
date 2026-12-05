using codeislife.Zest.Infrastructure.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Faz C — katalog form UX: ayrı create, fieldset, kategori select, medya partial.</summary>
public sealed class CatalogFormUxSmokeTests
{
    [Fact]
    public void Tip_ozel_surfaces_have_separate_create_views()
    {
        var root = FindRepoRoot();
        foreach (var folder in new[] { "Products", "ProductCategories", "Projects", "Articles", "CatalogAdmin" })
        {
            var create = Path.Combine(
                root,
                "src",
                "codeislife.Zest.Web.Admin",
                "Areas",
                "Admin",
                "Views",
                folder,
                "Create.cshtml");
            Assert.True(File.Exists(create), $"Eksik create view: {create}");
        }
    }

    [Fact]
    public void Index_lists_link_to_create_without_inline_create_form()
    {
        var root = FindRepoRoot();
        var productsIndex = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Products", "Index.cshtml"));
        Assert.Contains("/admin/products/create", productsIndex, StringComparison.Ordinal);
        Assert.DoesNotContain("asp-action=\"Create\"", productsIndex, StringComparison.Ordinal);

        var catalogIndex = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "CatalogAdmin", "Index.cshtml"));
        Assert.Contains("/admin/catalog/", catalogIndex, StringComparison.Ordinal);
        Assert.Contains("/create", catalogIndex, StringComparison.Ordinal);
        Assert.DoesNotContain("method=\"post\" action=\"/admin/catalog/", catalogIndex, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_detail_uses_human_labels_and_sections()
    {
        var root = FindRepoRoot();
        var detail = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Products", "Detail.cshtml"));
        Assert.Contains("zest-catalog-section", detail, StringComparison.Ordinal);
        Assert.Contains("Teknik özellikler", detail, StringComparison.Ordinal);
        Assert.Contains(">Galeri<", detail, StringComparison.Ordinal);
        Assert.Contains("İlgili ürünler", detail, StringComparison.Ordinal);
        Assert.DoesNotContain("JSON", detail, StringComparison.Ordinal);
        Assert.Contains("_CatalogCategorySelect", detail, StringComparison.Ordinal);
        Assert.Contains("_CatalogMediaField", detail, StringComparison.Ordinal);
    }

    [Fact]
    public void Schema_media_field_renders_server_side_picker_partial()
    {
        var root = FindRepoRoot();
        var fields = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Shared", "_CatalogSchemaField.cshtml"));
        var media = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Shared", "_CatalogMediaField.cshtml"));

        Assert.Contains("_CatalogMediaField", fields, StringComparison.Ordinal);
        Assert.Contains("data-zest-media-picker", media, StringComparison.Ordinal);
        Assert.Contains("Medya kütüphanesinden seçin veya URL yazın", media, StringComparison.Ordinal);
    }

    [Fact]
    public void Seed_labels_drop_json_jargon()
    {
        var product = ZestCatalogTypeSeeds.Product();
        Assert.DoesNotContain(
            product.Fields,
            f => f.Label.Contains("JSON", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(product.Fields, f => f.Label == "Galeri");
        Assert.Contains(product.Fields, f => f.Label == "Teknik özellikler");
        Assert.Contains(product.Fields, f => f.Label == "İlgili ürünler");
        Assert.Contains(product.Fields, f => f.Label == "Kategori");
    }

    [Fact]
    public void Controllers_expose_get_create()
    {
        var root = FindRepoRoot();
        var products = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "ProductsController.cs"));
        Assert.Contains("public async Task<IActionResult> Create(CancellationToken", products, StringComparison.Ordinal);
        Assert.Contains("LoadCategoryOptionsAsync", products, StringComparison.Ordinal);

        var catalog = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "CatalogAdminController.cs"));
        Assert.Contains("[HttpGet(\"create\")]", catalog, StringComparison.Ordinal);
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
