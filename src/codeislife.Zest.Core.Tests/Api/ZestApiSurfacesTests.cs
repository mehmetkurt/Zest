using codeislife.Zest.Core.Api;
using Xunit;

namespace codeislife.Zest.Core.Tests.Api;

public sealed class ZestApiSurfacesTests
{
    [Theory]
    [InlineData("/admin/api/pages", true, false)]
    [InlineData("/admin/api/forms", true, false)]
    [InlineData("/admin/api/media", true, false)]
    [InlineData("/api/pages/home", false, true)]
    [InlineData("/api/forms/iletisim", false, true)]
    [InlineData("/admin", false, false)]
    [InlineData("/_zest/theme", false, false)]
    public void Prefixes_keep_admin_and_content_disjoint(string path, bool admin, bool content)
    {
        Assert.Equal(admin, ZestApiSurfaces.IsAdminPath(path));
        Assert.Equal(content, ZestApiSurfaces.IsContentPath(path));
        Assert.False(ZestApiSurfaces.IsAdminPath(path) && ZestApiSurfaces.IsContentPath(path));
    }
}
