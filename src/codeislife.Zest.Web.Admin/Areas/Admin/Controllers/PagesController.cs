using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Infrastructure.Contents;
using codeislife.Zest.Web.Admin.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Contents Admin shell — sayfa listesi/oluşturma + canvas edit mount + draft preview.
/// Create/Save draft = edit; Publish/Unpublish = ayrı yetki (Save ≠ Publish).
/// </summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanEdit)]
[Route("admin/pages")]
public sealed class PagesController(
    IPageDraftEditor drafts,
    IPagePublisher publisher,
    IPreviewDraftTokenService previewTokens,
    IPublicEditorSessionService publicEditorSessions,
    IOptions<ZestHostOptions> hostOptions,
    IMediaAltInventory altInventory,
    IZestFeatureRegistry features) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sayfalar";
        ViewData["Nav"] = "pages";
        // Liste CTA: Feature aktif → «Studio'yu aç»; yoksa «Düzenle» (fallback bozulmaz).
        ViewData["StudioActive"] = ZestStudioAvailability.IsMountEnabled(features);
        ViewData["PublicBaseUrl"] = hostOptions.Value.NormalizePublicBaseUrl();
        var pages = await drafts.ListDraftsAsync(cancellationToken).ConfigureAwait(false);
        return View(pages);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string title,
        string? slug,
        CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Sayfalar";
        ViewData["Nav"] = "pages";

        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Sayfa başlığı gerekli.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            // Create yalnızca draft üretir — yayın burada yok (Save ≠ Publish).
            var created = await drafts.CreateAsync(title, slug, cancellationToken).ConfigureAwait(false);
            TempData["Message"] = $"Sayfa oluşturuldu: {created.Title}";
            return RedirectToAction(nameof(Edit), new { pageId = created.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet("{pageId:guid}/edit")]
    public async Task<IActionResult> Edit(
        Guid pageId,
        [FromQuery] string? returnUrl,
        [FromQuery] string? slug = null,
        CancellationToken cancellationToken = default)
    {
        var page = await drafts.GetDraftAsync(pageId, cancellationToken).ConfigureAwait(false);
        // Public deep-link: GUID Admin DB’de yoksa slug ile kurtar (open-studio asıl yol).
        if (page is null && !string.IsNullOrWhiteSpace(slug))
            page = await drafts.GetDraftBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        if (page is null)
            return NotFound();

        var resolvedId = page.Id;
        // Her edit yüklemesinde kısa ömürlü imzalı token (Save ≠ Publish).
        var token = previewTokens.Issue(resolvedId.ToString("D"));
        var studioActive = ZestStudioAvailability.IsMountEnabled(features);
        ViewData["Title"] = page.Title;
        ViewData["Nav"] = "pages";
        ViewData["PageId"] = resolvedId.ToString("D");
        ViewData["DraftToken"] = token;
        ViewData["PreviewUrl"] = Url.Action(nameof(Preview), new { pageId = resolvedId, token })
            ?? $"/admin/pages/{resolvedId:D}/preview?token={Uri.EscapeDataString(token)}";
        ViewData["CanPublish"] = User.CanPublish();
        // B1: Feature yok/deaktif → data-studio=0 (fallback); IsActivated kayıt yokken fırlatmaz.
        ViewData["StudioActive"] = studioActive;
        // Page Studio in-context: Feature açıkken immersive shell (hub-only değil).
        ViewData["StudioImmersive"] = studioActive;
        ViewData["StudioCloseUrl"] = ResolveCloseUrl(returnUrl);
        return View(page);
    }

    /// <summary>
    /// Public Studio CTA köprüsü — slug (+ opsiyonel pageId) → immersive edit.
    /// GUID Admin’de yoksa slug ile draft bulunur (ayrı seed / CWD DB drift 404’sünü keser).
    /// </summary>
    [HttpGet("open-studio")]
    public async Task<IActionResult> OpenStudio(
        [FromQuery] string? slug,
        [FromQuery] Guid? pageId,
        [FromQuery] string? returnUrl,
        CancellationToken cancellationToken = default)
    {
        DynamicPageDocument? page = null;
        if (pageId is { } id && id != Guid.Empty)
            page = await drafts.GetDraftAsync(id, cancellationToken).ConfigureAwait(false);

        if (page is null)
        {
            var key = string.IsNullOrWhiteSpace(slug) ? "home" : slug.Trim();
            page = await drafts.GetDraftBySlugAsync(key, cancellationToken).ConfigureAwait(false);
        }

        if (page is null)
            return NotFound();

        return RedirectToAction(nameof(Edit), new { pageId = page.Id, returnUrl });
    }

    /// <summary>
    /// Public storefront’ta Edit/Studio şeridi için editör oturumu aç — bridge → Public cookie.
    /// </summary>
    [HttpGet("{pageId:guid}/open-public")]
    public async Task<IActionResult> OpenPublic(
        Guid pageId,
        [FromQuery] bool draft = false,
        CancellationToken cancellationToken = default)
    {
        var page = await drafts.GetDraftAsync(pageId, cancellationToken).ConfigureAwait(false);
        if (page is null)
            return NotFound();

        var hosts = hostOptions.Value;
        var publicRoot = hosts.NormalizePublicBaseUrl();
        var path = string.Equals(page.Slug, "home", StringComparison.OrdinalIgnoreCase)
            ? "/"
            : "/" + page.Slug.TrimStart('/');
        if (draft)
            path = path.Contains('?', StringComparison.Ordinal)
                ? path + "&" + PublicEditorChrome.DraftQuery + "=1"
                : path + "?" + PublicEditorChrome.DraftQuery + "=1";

        var token = publicEditorSessions.Issue();
        var enter = ZestStudioReturnUrls.CombinePublic(
            publicRoot,
            $"/_zest/editor/enter?token={Uri.EscapeDataString(token)}&return={Uri.EscapeDataString(path)}");
        return Redirect(enter);
    }

    /// <summary>Close → güvenli local returnUrl, allowlisted Public absolute URL veya sayfa listesi.</summary>
    private string ResolveCloseUrl(string? returnUrl)
    {
        var fallback = Url.Action(nameof(Index)) ?? "/admin/pages";
        return ZestStudioReturnUrls.Resolve(
            returnUrl,
            hostOptions.Value.NormalizePublicBaseUrl(),
            Url.IsLocalUrl,
            fallback);
    }

    [HttpPost("{pageId:guid}/publish")]
    [Authorize(Policy = ZestAuthPolicies.CanPublish)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(
        Guid pageId,
        string? note,
        CancellationToken cancellationToken = default)
    {
        if (!await MediaAltPublishGuard.TryAllowAsync(this, altInventory, publishing: true, cancellationToken)
                .ConfigureAwait(false))
            return RedirectToAction(nameof(Edit), new { pageId });

        try
        {
            var revision = await publisher.PublishAsync(pageId, note, cancellationToken)
                .ConfigureAwait(false);
            TempData["Message"] = $"Yayınlandı — revizyon #{revision.Number}";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Edit), new { pageId });
    }

    [HttpPost("{pageId:guid}/unpublish")]
    [Authorize(Policy = ZestAuthPolicies.CanPublish)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unpublish(Guid pageId, CancellationToken cancellationToken = default)
    {
        try
        {
            await publisher.UnpublishAsync(pageId, cancellationToken).ConfigureAwait(false);
            TempData["Message"] = "Yayından kaldırıldı.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Edit), new { pageId });
    }

    /// <summary>Draft viewport — iframe / yeni pencere; SignalR ile editor senkronu.</summary>
    [HttpGet("{pageId}/preview")]
    public IActionResult Preview(string pageId, [FromQuery] string? token)
    {
        if (string.IsNullOrWhiteSpace(pageId))
            return BadRequest("Sayfa kimliği gerekli.");

        if (string.IsNullOrWhiteSpace(token))
            return BadRequest("İmzalı preview token gerekli.");

        var payload = previewTokens.ValidateForPage(token.Trim(), pageId);
        if (payload is null)
            return BadRequest("Preview token geçersiz, süresi dolmuş veya sayfa ile eşleşmiyor.");

        ViewData["PageId"] = pageId;
        ViewData["DraftToken"] = token.Trim();
        ViewData["Title"] = "Draft önizleme";
        ViewData["TokenExpiresAtUtc"] = payload.ExpiresAtUtc.ToString("O");
        ViewData["StudioActive"] = ZestStudioAvailability.IsMountEnabled(features);
        ViewData["EditUrl"] = Url.Action(nameof(Edit), new { pageId, returnUrl = Url.Action(nameof(Preview), new { pageId, token }) })
            ?? $"/admin/pages/{pageId}/edit";
        return View();
    }
}
