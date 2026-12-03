using System.Net;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Live DynamicPage + tema zone’ları + global pane assignment — Public HTML uçtan uca.
/// </summary>
public sealed class PublicLivePageRenderer(
    ICanvasHtmlRenderer canvasHtml,
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IZestSettings? settings = null) : IPublicLivePageRenderer
{
    public async Task<string> RenderAsync(
        DynamicPageDocument livePage,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(livePage);
        ArgumentNullException.ThrowIfNull(theme);

        if (livePage.Status != PagePublicationStatus.Published)
            throw new InvalidOperationException("Public renderer yalnızca Published sayfa kabul eder.");

        var liveRows = livePage.LiveRows ?? [];
        var body = canvasHtml.RenderBody(liveRows);
        var contentHtml = WrapContent(livePage, body);
        var assigned = await paneAssignments
            .RenderAssignedZonesAsync(theme, cancellationToken)
            .ConfigureAwait(false);
        var zones = DefaultThemeZoneContent.Build(
            theme,
            features: null,
            contentHtml: contentHtml,
            assignedZoneHtml: assigned,
            settings: settings);
        return themePageRenderer.Render(
            theme,
            zones,
            documentTitle: seo?.Title ?? livePage.Title,
            seo: seo,
            settings: settings);
    }

    private static string WrapContent(DynamicPageDocument page, string canvasHtml) =>
        $"""
            <main class="zest-site-content" id="zest-content" data-page-id="{Encode(page.Id.ToString("D"))}" data-page-slug="{Encode(page.Slug)}" data-page-status="Published">
        {canvasHtml}    </main>

        """;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
