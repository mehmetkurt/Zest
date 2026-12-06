using System.Net;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Editör oturumunda Public’te taslak satırları gösterir (Save ≠ Publish; canlıya sızmaz).
/// </summary>
public sealed class PublicEditorDraftRenderer(
    ICanvasHtmlRenderer canvasHtml,
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IZestSettings? settings = null)
{
    public async Task<string> RenderDraftAsync(
        DynamicPageDocument draftPage,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(draftPage);
        ArgumentNullException.ThrowIfNull(theme);

        var rows = draftPage.Rows ?? [];
        var body = canvasHtml.RenderBody(rows);
        var contentHtml = WrapContent(draftPage, body);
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
            documentTitle: (seo?.Title ?? draftPage.Title) + " (taslak)",
            seo: seo,
            settings: settings);
    }

    private static string WrapContent(DynamicPageDocument page, string canvasHtml) =>
        $"""
            <main class="zest-site-content" id="zest-content" data-page-id="{Encode(page.Id.ToString("D"))}" data-page-slug="{Encode(page.Slug)}" data-page-status="Draft" data-zest-editor-draft="1">
        {canvasHtml}    </main>

        """;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
