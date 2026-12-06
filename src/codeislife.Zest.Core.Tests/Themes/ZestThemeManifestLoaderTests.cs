using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Themes;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

public sealed class ZestThemeManifestLoaderTests
{
    [Fact]
    public void Parse_reads_zones_and_assets()
    {
        const string json = """
            {
              "id": "Zest.Theme.Default",
              "name": "Default",
              "version": "0.1.0",
              "requiresZest": ">=0.1.0",
              "description": "test",
              "zones": [
                { "id": "Header", "displayName": "Header", "role": "header" },
                { "id": "Content", "displayName": "Content", "role": "content" },
                { "id": "Footer", "displayName": "Footer", "role": "footer" }
              ],
              "assets": [
                { "path": "/themes/default/theme.css", "kind": "css", "surface": "public", "order": 5 }
              ]
            }
            """;

        var manifest = ZestThemeManifestLoader.Parse(json);

        Assert.Equal("Zest.Theme.Default", manifest.Id);
        Assert.Equal("Default", manifest.Name);
        Assert.Equal("0.1.0", manifest.Version);
        Assert.Equal(3, manifest.Zones.Count);
        Assert.Equal(["Header", "Content", "Footer"], manifest.ZoneIds);
        Assert.Equal(ZestThemeZoneRole.Content, manifest.Zones[1].Role);
        Assert.Single(manifest.Assets);
        Assert.Equal("/themes/default/theme.css", manifest.Assets[0].Path);
        Assert.Equal(ZestAssetKind.Css, manifest.Assets[0].Kind);
        Assert.Equal(ZestAssetSurface.Public, manifest.Assets[0].Surface);
        Assert.Equal(5, manifest.Assets[0].Order);
    }

    [Fact]
    public void Parse_rejects_missing_content_zone()
    {
        const string json = """
            {
              "id": "Zest.Theme.Bad",
              "name": "Bad",
              "version": "1.0.0",
              "zones": [
                { "id": "Header", "role": "header" }
              ]
            }
            """;

        Assert.ThrowsAny<Exception>(() => ZestThemeManifestLoader.Parse(json));
    }

    [Fact]
    public void Parse_rejects_missing_id()
    {
        const string json = """{ "name": "X", "version": "1.0.0", "zones": [ { "id": "Content", "role": "content" } ] }""";
        Assert.ThrowsAny<Exception>(() => ZestThemeManifestLoader.Parse(json));
    }
}
