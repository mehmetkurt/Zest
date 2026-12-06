using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

public sealed class ZestAssetDocumentTests
{
    [Fact]
    public void Widget_parse_reads_assets_parity_with_module_schema()
    {
        const string json = """
            {
              "id": "callout",
              "version": "0.2.0",
              "label": "Callout",
              "assets": [
                { "path": "public/css/callout.css", "kind": "css", "surface": "public", "order": 50 },
                { "path": "public/js/callout.js", "kind": "js", "surface": "both", "order": 51 },
                { "path": "public/fonts/callout.woff2", "kind": "font", "surface": "public" }
              ]
            }
            """;

        var manifest = ZestWidgetManifestLoader.Parse(json);

        Assert.Equal(3, manifest.Assets.Count);
        Assert.Equal("public/css/callout.css", manifest.Assets[0].Path);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
        Assert.Equal(ZestAssetSurface.Public, manifest.Assets[0].Surface);
        Assert.Equal(50, manifest.Assets[0].Order);
        Assert.Equal(ZestAssetSurface.Both, manifest.Assets[1].Surface);
        Assert.Equal(ZestAssetKind.Font, manifest.Assets[2].Kind);
        Assert.Equal(0, manifest.Assets[2].Order);
    }

    [Fact]
    public void Widget_parse_skips_unknown_kind_keeps_known()
    {
        const string json = """
            {
              "id": "callout",
              "version": "0.2.0",
              "label": "Callout",
              "assets": [
                { "path": "public/css/callout.css", "kind": "css", "surface": "public" },
                { "path": "public/x.bin", "kind": "binary", "surface": "public" }
              ]
            }
            """;

        var manifest = ZestWidgetManifestLoader.Parse(json);

        Assert.Single(manifest.Assets);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
    }

    [Fact]
    public void Missing_surface_defaults_to_public()
    {
        const string json = """
            {
              "id": "callout",
              "version": "0.2.0",
              "label": "Callout",
              "assets": [
                { "path": "public/css/callout.css", "kind": "css" }
              ]
            }
            """;

        var manifest = ZestWidgetManifestLoader.Parse(json);

        Assert.Equal(ZestAssetSurface.Public, manifest.Assets[0].Surface);
    }

    [Theory]
    [InlineData(ZestAssetSurface.Admin, ZestAssetSurface.Admin, true)]
    [InlineData(ZestAssetSurface.Admin, ZestAssetSurface.Public, false)]
    [InlineData(ZestAssetSurface.Public, ZestAssetSurface.Public, true)]
    [InlineData(ZestAssetSurface.Both, ZestAssetSurface.Admin, true)]
    [InlineData(ZestAssetSurface.Both, ZestAssetSurface.Public, true)]
    [InlineData(ZestAssetSurface.Admin, ZestAssetSurface.Both, true)]
    public void Surface_matches_host_filter(
        ZestAssetSurface asset,
        ZestAssetSurface host,
        bool expected)
    {
        Assert.Equal(expected, ZestAssetSurfaces.Matches(asset, host));
    }
}
