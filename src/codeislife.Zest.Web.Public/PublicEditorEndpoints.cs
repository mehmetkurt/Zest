using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Infrastructure.Contents;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Public;

/// <summary>Public Website Edit — editor enter/exit + HTML chrome enjeksiyonu.</summary>
internal static class PublicEditorEndpoints
{
    public static void MapPublicEditorBridge(this WebApplication app)
    {
        app.MapGet("/_zest/editor/enter", (
            HttpRequest request,
            HttpResponse response,
            string? token,
            string? @return,
            IPublicEditorSessionService sessions) =>
        {
            if (string.IsNullOrWhiteSpace(token) || !sessions.TryValidate(token, out _))
                return Results.BadRequest("Geçersiz veya süresi dolmuş editör oturumu.");

            var path = SanitizeReturnPath(@return);
            response.Cookies.Append(
                PublicEditorChrome.CookieName,
                token.Trim(),
                new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = request.IsHttps,
                    MaxAge = TimeSpan.FromHours(8),
                    Path = "/"
                });
            return Results.Redirect(path);
        });

        app.MapGet("/_zest/editor/exit", (HttpResponse response, string? @return) =>
        {
            response.Cookies.Delete(PublicEditorChrome.CookieName);
            return Results.Redirect(SanitizeReturnPath(@return));
        });
    }

    public static bool TryGetEditorSession(
        HttpRequest request,
        IPublicEditorSessionService sessions,
        out PublicEditorSessionPayload? payload)
    {
        payload = null;
        if (!request.Cookies.TryGetValue(PublicEditorChrome.CookieName, out var token)
            || string.IsNullOrWhiteSpace(token))
            return false;
        return sessions.TryValidate(token, out payload);
    }

    public static bool WantsDraft(HttpRequest request)
        => string.Equals(request.Query[PublicEditorChrome.DraftQuery], "1", StringComparison.Ordinal)
           || string.Equals(request.Query[PublicEditorChrome.DraftQuery], "true", StringComparison.OrdinalIgnoreCase);

    public static string InjectChromeIfEditor(
        string html,
        HttpRequest request,
        DynamicPageDocument page,
        bool showingDraft,
        IOptions<ZestHostOptions> hosts,
        IZestFeatureRegistry features,
        bool editorActive)
    {
        if (!editorActive)
            return html;

        var host = hosts.Value;
        var publicRoot = host.NormalizePublicBaseUrl();
        var adminRoot = host.NormalizeAdminBaseUrl();
        var path = request.Path.HasValue ? request.Path.Value! : "/";
        if (request.QueryString.HasValue)
            path += request.QueryString.Value;
        var absoluteReturn = ZestStudioReturnUrls.CombinePublic(publicRoot, path);
        var studio = ZestStudioAvailability.IsMountEnabled(features);
        var editUrl = PublicEditorChrome.BuildAdminEditUrl(
            adminRoot, page.Id, absoluteReturn, studio, page.Slug);
        var exitUrl = "/_zest/editor/exit?return=" + Uri.EscapeDataString(
            showingDraft
                ? path.Replace("?" + PublicEditorChrome.DraftQuery + "=1", "", StringComparison.OrdinalIgnoreCase)
                    .Replace("&" + PublicEditorChrome.DraftQuery + "=1", "", StringComparison.OrdinalIgnoreCase)
                : path);

        return PublicEditorChrome.Inject(
            html,
            new PublicEditorChrome.Model(
                page.Id,
                page.Title,
                path,
                editUrl,
                studio,
                showingDraft,
                exitUrl));
    }

    public static async Task<DynamicPageDocument?> FindDraftBySlugAsync(
        IPageDraftEditor drafts,
        string slug,
        CancellationToken cancellationToken)
    {
        var all = await drafts.ListDraftsAsync(cancellationToken).ConfigureAwait(false);
        return all.FirstOrDefault(p =>
            string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
    }

    private static string SanitizeReturnPath(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return "/";
        var t = raw.Trim();
        if (!t.StartsWith('/') || t.StartsWith("//", StringComparison.Ordinal))
            return "/";
        return t;
    }
}
