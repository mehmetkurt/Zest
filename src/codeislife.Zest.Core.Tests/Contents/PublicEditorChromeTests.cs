using codeislife.Zest.Infrastructure.Contents;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

public sealed class PublicEditorChromeTests
{
    [Fact]
    public void Inject_adds_bar_before_body_close()
    {
        var html = "<html><body><main>x</main></body></html>";
        var next = PublicEditorChrome.Inject(
            html,
            new PublicEditorChrome.Model(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "Ana Sayfa",
                "/",
                "http://localhost:5289/admin/pages/open-studio?slug=home&pageId=11111111-1111-1111-1111-111111111111&returnUrl=http%3A%2F%2Flocalhost%3A5122%2F",
                StudioActive: true,
                ShowingDraft: false,
                ExitUrl: "/_zest/editor/exit?return=%2F"));

        Assert.Contains("data-zest-public-editor=\"1\"", next, StringComparison.Ordinal);
        Assert.Contains("Studio’yu a&#231;", next, StringComparison.Ordinal);
        Assert.Contains("data-zest-studio-open", next, StringComparison.Ordinal);
        Assert.Contains("zest_draft", next, StringComparison.Ordinal);
        Assert.Contains("Canlı sayfa", next, StringComparison.Ordinal);
        Assert.EndsWith("</html>", next.TrimEnd(), StringComparison.Ordinal);
        Assert.Contains("</aside>\n</body>", next, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildAdminEditUrl_encodes_public_return_via_open_studio()
    {
        var url = PublicEditorChrome.BuildAdminEditUrl(
            "http://localhost:5289/",
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "http://localhost:5122/about?zest_draft=1",
            studioActive: true,
            slug: "about");
        Assert.Contains("/admin/pages/open-studio?", url, StringComparison.Ordinal);
        Assert.Contains("slug=about", url, StringComparison.Ordinal);
        Assert.Contains("pageId=22222222-2222-2222-2222-222222222222", url, StringComparison.Ordinal);
        Assert.Contains("returnUrl=", url, StringComparison.Ordinal);
        Assert.Contains("5122", url, StringComparison.Ordinal);
    }
}
