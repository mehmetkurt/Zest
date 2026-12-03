using System.Net;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Live DynamicPage + tema zone’ları — Public HTML uçtan uca.
/// </summary>
public sealed class PublicLivePageRenderer(
    ICanvasHtmlRenderer canvasHtml,
    IThemePageRenderer themePageRenderer) : IPublicLivePageRenderer
{
    public string Render(DynamicPageDocument livePage, IZestTheme theme)
    {
        ArgumentNullException.ThrowIfNull(livePage);
        ArgumentNullException.ThrowIfNull(theme);

        if (livePage.Status != PagePublicationStatus.Published)
            throw new InvalidOperationException("Public renderer yalnızca Published sayfa kabul eder.");

        var liveRows = livePage.LiveRows ?? [];
        var body = canvasHtml.RenderBody(liveRows);
        var contentHtml = WrapContent(livePage, body);
        var zones = DefaultThemeZoneContent.Build(theme, features: null, contentHtml: contentHtml);
        return themePageRenderer.Render(theme, zones, documentTitle: livePage.Title);
    }

    private static string WrapContent(DynamicPageDocument page, string canvasHtml) =>
        $"""
            <main class="zest-site-content" id="zest-content" data-page-id="{Encode(page.Id.ToString("D"))}" data-page-slug="{Encode(page.Slug)}" data-page-status="Published">
        {canvasHtml}    </main>

        """;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
