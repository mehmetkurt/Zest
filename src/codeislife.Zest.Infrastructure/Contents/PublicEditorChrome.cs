using System.Net;
using System.Text;
using codeislife.Zest.Core.Studio;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Public HTML’e Website Edit şeridi — yetkili editör oturumunda Studio/Edit CTA.
/// </summary>
public static class PublicEditorChrome
{
    public const string CookieName = "zest.public.editor";
    public const string DraftQuery = "zest_draft";

    public sealed record Model(
        Guid PageId,
        string PageTitle,
        string PublicPath,
        string AdminEditUrl,
        bool StudioActive,
        bool ShowingDraft,
        string? ExitUrl);

    /// <summary><c>&lt;/body&gt;</c> öncesine sticky Edit/Studio bar enjekte eder.</summary>
    public static string Inject(string html, Model model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);
        ArgumentNullException.ThrowIfNull(model);

        var bar = BuildBar(model);
        var idx = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return html + bar;

        return html.Insert(idx, bar);
    }

    public static string BuildBar(Model model)
    {
        var cta = model.StudioActive ? "Studio’yu aç" : "Düzenle";
        var mode = model.ShowingDraft
            ? "Taslak önizleme (Save ≠ Publish)"
            : "Canlı sayfa — taslak için ?zest_draft=1";
        var draftToggle = model.ShowingDraft
            ? $"<a class=\"zest-pe-link\" href=\"{Encode(StripDraftQuery(model.PublicPath))}\">Canlıya dön</a>"
            : $"<a class=\"zest-pe-link\" href=\"{Encode(WithDraftQuery(model.PublicPath))}\" title=\"Kaydedilmiş taslağı göster — Yayınla olmadan canlı değişmez\">Taslağı göster (?zest_draft)</a>";

        var exit = string.IsNullOrWhiteSpace(model.ExitUrl)
            ? ""
            : $"<a class=\"zest-pe-link\" href=\"{Encode(model.ExitUrl)}\">Editör oturumunu kapat</a>";

        var sb = new StringBuilder(1024);
        sb.Append("""
<style id="zest-public-editor-chrome">
.zest-pe-bar{position:fixed;z-index:99999;left:0;right:0;bottom:0;display:flex;flex-wrap:wrap;gap:.75rem;align-items:center;justify-content:space-between;padding:.65rem 1rem;background:#111827;color:#f9fafb;font:14px/1.4 system-ui,sans-serif;box-shadow:0 -4px 24px rgba(0,0,0,.25)}
.zest-pe-bar a{color:#fbbf24;text-decoration:none;font-weight:600}
.zest-pe-bar a:hover{text-decoration:underline}
.zest-pe-meta{opacity:.85;font-size:12px}
.zest-pe-actions{display:flex;flex-wrap:wrap;gap:.75rem;align-items:center}
.zest-pe-cta{display:inline-flex;align-items:center;gap:.35rem;padding:.4rem .85rem;border-radius:6px;background:#f59e0b;color:#111827!important;font-weight:700}
.zest-pe-link{font-weight:500!important;color:#e5e7eb!important}
body{padding-bottom:3.5rem}
</style>
""");
        sb.Append("<aside class=\"zest-pe-bar\" data-zest-public-editor=\"1\" role=\"region\" aria-label=\"Page Studio public edit\">");
        sb.Append("<div><strong>Page Studio</strong> · ");
        sb.Append(Encode(mode));
        sb.Append(" · <span class=\"zest-pe-meta\">");
        sb.Append(Encode(model.PageTitle));
        sb.Append("</span></div>");
        sb.Append("<div class=\"zest-pe-actions\">");
        sb.Append(draftToggle);
        if (exit.Length > 0)
            sb.Append(exit);
        sb.Append("<a class=\"zest-pe-cta\" data-zest-studio-open href=\"")
            .Append(Encode(model.AdminEditUrl))
            .Append("\">")
            .Append(Encode(cta))
            .Append("</a>");
        sb.Append("</div></aside>\n");
        return sb.ToString();
    }

    public static string BuildAdminEditUrl(
        string adminBaseUrl,
        Guid pageId,
        string publicReturnAbsoluteUrl,
        bool studioActive,
        string? slug = null)
    {
        var root = adminBaseUrl.Trim().TrimEnd('/');
        var returnQs = Uri.EscapeDataString(publicReturnAbsoluteUrl);
        // Studio/fallback aynı immersive edit; Feature kapalıysa da edit açılır (data-studio=0).
        _ = studioActive;
        // open-studio: slug ile Admin draft çöz — GUID drift / ayrı seed DB → boş 404 olmasın.
        var slugQs = Uri.EscapeDataString(
            string.IsNullOrWhiteSpace(slug) ? "home" : slug.Trim());
        return $"{root}/admin/pages/open-studio?slug={slugQs}&pageId={pageId:D}&returnUrl={returnQs}";
    }

    private static string WithDraftQuery(string path)
    {
        if (path.Contains($"{DraftQuery}=", StringComparison.Ordinal))
            return path;
        return path.Contains('?', StringComparison.Ordinal)
            ? path + "&" + DraftQuery + "=1"
            : path + "?" + DraftQuery + "=1";
    }

    private static string StripDraftQuery(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "/";
        var qIdx = path.IndexOf('?', StringComparison.Ordinal);
        if (qIdx < 0)
            return path;
        var basePath = path[..qIdx];
        var query = path[(qIdx + 1)..];
        var parts = query.Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => !p.StartsWith(DraftQuery + "=", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(p, DraftQuery, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        return parts.Length == 0 ? basePath : basePath + "?" + string.Join('&', parts);
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
