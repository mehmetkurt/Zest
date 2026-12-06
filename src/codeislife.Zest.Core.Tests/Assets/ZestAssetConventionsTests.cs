using codeislife.Zest.Core.Assets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

public sealed class ZestAssetConventionsTests
{
    [Theory]
    [InlineData("admin/css/media.css", true)]
    [InlineData("public/js/forms.js", true)]
    [InlineData("/themes/default/theme.css", true)]
    [InlineData("https://fonts.googleapis.com/css2?family=x", true)]
    [InlineData("styles/admin/x.scss", false)]
    [InlineData("", false)]
    public void IsConventionalOrLegacyPath_accepts_wwwroot_or_legacy(string path, bool expected)
    {
        Assert.Equal(expected, ZestAssetConventions.IsConventionalOrLegacyPath(path));
    }

    [Fact]
    public void BuildStaticWebAssetUrl_joins_assembly_and_relative_path()
    {
        var url = ZestAssetConventions.BuildStaticWebAssetUrl(
            "codeislife.Zest.Modules.Media",
            "admin/css/media.css");

        Assert.Equal(
            "/_content/codeislife.Zest.Modules.Media/admin/css/media.css",
            url);
    }

    [Fact]
    public void AppendVersionQuery_adds_v_parameter()
    {
        Assert.Equal(
            "/_content/X/admin/css/a.css?v=0.8.0",
            ZestAssetConventions.AppendVersionQuery("/_content/X/admin/css/a.css", "0.8.0"));

        Assert.Equal(
            "/x?existing=1&v=1.0.0",
            ZestAssetConventions.AppendVersionQuery("/x?existing=1", "1.0.0"));
    }
}
