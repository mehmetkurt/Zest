using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Updates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Update / backup boru hattı — yalnızca manuel tetik (<c>zest.updates</c>; kör self-update yok).
/// </summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanRunUpdates)]
public sealed class UpdatesController(
    IUpdatePipeline pipeline,
    IUpdateQuarantine quarantine) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Güncelleme / Yedek";
        ViewData["Nav"] = "updates";
        var status = await pipeline.GetStatusAsync(cancellationToken).ConfigureAwait(false);
        return View(status);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Güncelleme / Yedek";
        ViewData["Nav"] = "updates";

        var result = await pipeline.RunAsync(new UpdatePipelineRequest(), cancellationToken)
            .ConfigureAwait(false);

        if (result.Succeeded)
            TempData["Message"] = "Pipeline tamamlandı (preflight → backup → migrate → verify).";
        else
            TempData["Error"] = result.Error ?? "Pipeline başarısız.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearQuarantine(CancellationToken cancellationToken)
    {
        await quarantine.ClearAsync(cancellationToken).ConfigureAwait(false);
        TempData["Message"] = "Quarantine temizlendi. Yeniden manuel tetikleyebilirsiniz.";
        return RedirectToAction(nameof(Index));
    }
}
