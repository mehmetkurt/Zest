using codeislife.Zest.Core.Studio;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class ZestStudioReturnUrlsTests
{
    [Theory]
    [InlineData("/admin/pages", true)]
    [InlineData("/admin/pages/x/preview", true)]
    [InlineData("http://localhost:5122/", true)]
    [InlineData("http://localhost:5122/about", true)]
    [InlineData("http://localhost:5122/about?zest_draft=1", true)]
    [InlineData("https://evil.example/phish", false)]
    [InlineData("http://localhost:9999/about", false)]
    [InlineData("//evil.example", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsAllowed_local_or_public_host(string? url, bool expected)
    {
        static bool IsLocal(string u) =>
            u.StartsWith('/') && !u.StartsWith("//", StringComparison.Ordinal);

        var ok = ZestStudioReturnUrls.IsAllowed(url, "http://localhost:5122", IsLocal);
        Assert.Equal(expected, ok);
    }

    [Fact]
    public void Resolve_falls_back_when_disallowed()
    {
        static bool IsLocal(string u) => u.StartsWith('/') && !u.StartsWith("//");
        var resolved = ZestStudioReturnUrls.Resolve(
            "https://evil.example/",
            "http://localhost:5122",
            IsLocal,
            "/admin/pages");
        Assert.Equal("/admin/pages", resolved);
    }

    [Fact]
    public void CombinePublic_joins_path()
    {
        Assert.Equal(
            "http://localhost:5122/about",
            ZestStudioReturnUrls.CombinePublic("http://localhost:5122/", "/about"));
        Assert.Equal(
            "http://localhost:5122/",
            ZestStudioReturnUrls.CombinePublic("http://localhost:5122", ""));
    }
}
