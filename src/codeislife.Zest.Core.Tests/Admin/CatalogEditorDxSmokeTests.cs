using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>
/// Phase 8 madde 5 — katalog editör DX paket yüzeyi (TS ClientApp; runtime smoke ayrı).
/// Bu test dosya sözleşmesini korur: entry admin-core katalog editörü import eder.
/// </summary>
public sealed class CatalogEditorDxSmokeTests
{
    [Fact]
    public void Admin_clientapp_includes_catalog_editor_module()
    {
        var root = FindRepoRoot();
        var catalogEditor = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "catalog-editor.ts");
        var adminCore = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Web.Admin",
            "ClientApp",
            "src",
            "admin-core.ts");

        Assert.True(File.Exists(catalogEditor), $"Eksik: {catalogEditor}");
        Assert.True(File.Exists(adminCore), $"Eksik: {adminCore}");

        var core = File.ReadAllText(adminCore);
        Assert.Contains("initCatalogEditors", core, StringComparison.Ordinal);
        // M2: media picker Modules.Media SWA — shell entry’de init yok
        Assert.DoesNotContain("initMediaPicker", core, StringComparison.Ordinal);
        Assert.Contains("Modules.Media", core, StringComparison.Ordinal);

        var editor = File.ReadAllText(catalogEditor);
        Assert.Contains("initSpecsBuilder", editor, StringComparison.Ordinal);
        Assert.Contains("initGalleryBuilder", editor, StringComparison.Ordinal);
        Assert.Contains("initBodyLite", editor, StringComparison.Ordinal);
        Assert.Contains("data-zest-media-picker-value", editor, StringComparison.Ordinal);

        var mediaJs = Path.Combine(
            root, "src", "Modules", "codeislife.Zest.Modules.Media",
            "wwwroot", "admin", "js", "media-picker.js");
        Assert.True(File.Exists(mediaJs), $"Eksik: {mediaJs}");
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
