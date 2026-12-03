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
