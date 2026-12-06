using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

public sealed class ZestModuleManifestLoaderTests
{
    [Fact]
    public void Parse_reads_minimum_manifest_fields()
    {
        const string json = """
            {
              "id": "Zest.Contents",
              "name": "Contents",
              "version": "0.1.0",
              "requiresZest": ">=0.1.0",
              "dependencies": ["Zest.Media"],
              "description": "test"
            }
            """;

        var manifest = ZestModuleManifestLoader.Parse(json);

        Assert.Equal("Zest.Contents", manifest.Id);
        Assert.Equal("Contents", manifest.Name);
        Assert.Equal("0.1.0", manifest.Version);
        Assert.Equal(">=0.1.0", manifest.RequiresZest);
        Assert.Equal(["Zest.Media"], manifest.Dependencies);
        Assert.Equal("test", manifest.Description);
        Assert.Empty(manifest.AdminMenu);
        Assert.Empty(manifest.Assets);
    }

    [Fact]
    public void Parse_reads_assets_with_surface_and_order()
    {
        const string json = """
            {
              "id": "Zest.Forms",
              "name": "Forms",
              "version": "0.8.0",
              "assets": [
                { "path": "admin/css/forms-admin.css", "kind": "css", "surface": "admin", "order": 20 },
                { "path": "admin/js/form-builder.js", "kind": "js", "surface": "admin", "order": 20 },
                { "path": "public/css/forms-public.css", "kind": "css", "surface": "public", "order": 20 },
                { "path": "both/img/logo.png", "kind": "image", "surface": "both", "order": 5 }
              ]
            }
            """;

        var manifest = ZestModuleManifestLoader.Parse(json);

        Assert.Equal(4, manifest.Assets.Count);
        Assert.Equal("admin/css/forms-admin.css", manifest.Assets[0].Path);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
        Assert.Equal(ZestAssetSurface.Admin, manifest.Assets[0].Surface);
        Assert.Equal(20, manifest.Assets[0].Order);
        Assert.Equal(ZestAssetKind.Js, manifest.Assets[1].Kind);
        Assert.Equal(ZestAssetSurface.Public, manifest.Assets[2].Surface);
        Assert.Equal(ZestAssetKind.Image, manifest.Assets[3].Kind);
        Assert.Equal(ZestAssetSurface.Both, manifest.Assets[3].Surface);
    }

    [Fact]
    public void Parse_skips_unknown_asset_kind()
    {
        const string json = """
            {
              "id": "Zest.X",
              "name": "X",
              "version": "1.0.0",
              "assets": [
                { "path": "admin/css/ok.css", "kind": "css", "surface": "admin" },
                { "path": "admin/wasm/x.wasm", "kind": "wasm", "surface": "admin" },
                { "path": "admin/js/ok.js", "kind": "js", "surface": "admin", "order": 3 }
              ]
            }
            """;

        var manifest = ZestModuleManifestLoader.Parse(json);

        Assert.Equal(2, manifest.Assets.Count);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
        Assert.Equal(ZestAssetKind.Js, manifest.Assets[1].Kind);
        Assert.Equal(3, manifest.Assets[1].Order);
    }

    [Fact]
    public void Parse_reads_adminMenu_contributions()
    {
        const string json = """
            {
              "id": "Zest.X",
              "name": "X",
              "version": "1.0.0",
              "adminMenu": [
                {
                  "id": "x.list",
                  "label": "Liste",
                  "href": "/admin/x",
                  "navKey": "x",
                  "order": 5,
                  "permission": "zest.edit"
                }
              ]
            }
            """;

        var manifest = ZestModuleManifestLoader.Parse(json);
        Assert.Single(manifest.AdminMenu);
        Assert.Equal("x.list", manifest.AdminMenu[0].Id);
        Assert.Equal("zest.edit", manifest.AdminMenu[0].Permission);
    }

    [Fact]
    public void Parse_rejects_missing_id()
    {
        const string json = """{ "name": "X", "version": "1.0.0" }""";
        Assert.ThrowsAny<Exception>(() => ZestModuleManifestLoader.Parse(json));
    }
}
