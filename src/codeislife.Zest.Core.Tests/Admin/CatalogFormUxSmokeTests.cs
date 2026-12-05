using codeislife.Zest.Infrastructure.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Faz C UX — schema CatalogAdmin üzerinde korunur (ayrı create, fieldset, kategori, medya).</summary>
public sealed class CatalogFormUxSmokeTests
{
    [Fact]
    public void Schema_catalog_has_separate_create_view()
    {
        var root = FindRepoRoot();
        var create = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "CatalogAdmin",
            "Create.cshtml");
        Assert.True(File.Exists(create), $"Eksik create view: {create}");
    }

    [Fact]
    public void Index_lists_link_to_create_without_inline_create_form()
    {
        var root = FindRepoRoot();
        var catalogIndex = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "CatalogAdmin", "Index.cshtml"));
        Assert.Contains("/admin/catalog/", catalogIndex, StringComparison.Ordinal);
        Assert.Contains("/create", catalogIndex, StringComparison.Ordinal);
        Assert.DoesNotContain("method=\"post\" action=\"/admin/catalog/", catalogIndex, StringComparison.Ordinal);
    }

    [Fact]
    public void Schema_detail_uses_human_section_partials()
    {
        var root = FindRepoRoot();
        var detail = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "CatalogAdmin", "Detail.cshtml"));
        var fields = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Shared", "_CatalogSchemaFields.cshtml"));
        var field = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Views", "Shared", "_CatalogSchemaField.cshtml"));

        Assert.Contains("zest-catalog-section", detail, StringComparison.Ordinal);
        Assert.Contains("_CatalogSchemaFields", detail, StringComparison.Ordinal);
        Assert.Contains("Teknik özellikler", fields, StringComparison.Ordinal);
        Assert.Contains("_CatalogCategorySelect", field, StringComparison.Ordinal);
        Assert.Contains("_CatalogMediaField", field, StringComparison.Ordinal);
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
    public void Catalog_controller_exposes_get_create_and_nav_resolution()
    {
        var root = FindRepoRoot();
        var catalog = File.ReadAllText(Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Areas", "Admin", "Controllers", "CatalogAdminController.cs"));
        Assert.Contains("[HttpGet(\"create\")]", catalog, StringComparison.Ordinal);
        Assert.Contains("ResolveNavKey", catalog, StringComparison.Ordinal);
        Assert.Contains("LoadCategoryOptionsIfNeededAsync", catalog, StringComparison.Ordinal);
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
