using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>
/// Phase 8 madde 6 — schema-driven Catalog Admin yüzey sözleşmesi.
/// </summary>
public sealed class SchemaCatalogAdminSmokeTests
{
    [Fact]
    public void Admin_includes_schema_driven_catalog_controller_and_views()
    {
        var root = FindRepoRoot();
        var controller = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Controllers",
            "CatalogAdminController.cs");
        var index = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "CatalogAdmin",
            "Index.cshtml");
        var detail = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "CatalogAdmin",
            "Detail.cshtml");
        var fields = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "Shared",
            "_CatalogSchemaFields.cshtml");
        var contentTypes = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "Areas",
            "Admin",
            "Views",
            "ContentTypes",
            "Index.cshtml");

        Assert.True(File.Exists(controller), $"Eksik: {controller}");
        Assert.True(File.Exists(index), $"Eksik: {index}");
        Assert.True(File.Exists(detail), $"Eksik: {detail}");
        Assert.True(File.Exists(fields), $"Eksik: {fields}");

        var src = File.ReadAllText(controller);
        Assert.Contains("admin/catalog/{alias}", src, StringComparison.Ordinal);
        Assert.Contains("ResolveCatalogTypeAsync", src, StringComparison.Ordinal);
        Assert.Contains("CollectFieldValues", src, StringComparison.Ordinal);
        Assert.Contains("UsesCanvas", src, StringComparison.Ordinal);

        var ctIndex = File.ReadAllText(contentTypes);
        Assert.Contains("/admin/catalog/", ctIndex, StringComparison.Ordinal);
        Assert.Contains(">Katalog<", ctIndex, StringComparison.Ordinal);
    }

    [Fact]
    public void Catalog_editor_supports_schema_field_keys()
    {
        var root = FindRepoRoot();
        var editor = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "catalog-editor.ts");
        Assert.True(File.Exists(editor), $"Eksik: {editor}");

        var text = File.ReadAllText(editor);
        Assert.Contains("og-image", text, StringComparison.Ordinal);
        Assert.Contains("specs-json", text, StringComparison.Ordinal);
        Assert.Contains("gallery-json", text, StringComparison.Ordinal);
        Assert.Contains("related-product-slugs", text, StringComparison.Ordinal);
        Assert.Contains("data-zest-field-kind", text, StringComparison.Ordinal);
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
