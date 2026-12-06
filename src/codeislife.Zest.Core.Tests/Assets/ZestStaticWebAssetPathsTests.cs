using codeislife.Zest.Core.Assets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Assets;

public sealed class ZestStaticWebAssetPathsTests
{
    [Theory]
    [InlineData("/_content/codeislife.Zest.Modules.Media/admin/css/media.css", true)]
    [InlineData("/_content/X/admin", true)]
    [InlineData("/_content/X/Admin/js/x.js", true)]
    [InlineData("/_content/X/public/css/x.css", false)]
    [InlineData("/_content/X/both/img/a.png", false)]
    [InlineData("/themes/default/theme.css", false)]
    [InlineData("/assets/admin-core.css", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsAdminSurfaceContentPath_detects_admin_swa_segment(string? path, bool expected)
    {
        Assert.Equal(expected, ZestStaticWebAssetPaths.IsAdminSurfaceContentPath(path));
    }
}
