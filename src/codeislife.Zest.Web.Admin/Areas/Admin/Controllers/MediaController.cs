using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Medya kütüphanesi shell — picker + WebP thumb/medium + regenerate + alt envanter (<c>zest.media</c>).</summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanManageMedia)]
public sealed class MediaController(
    IMediaLibrary library,
    IMediaAltInventory altInventory) : Controller
{
    public async Task<IActionResult> Index(
        bool? altMissing = null,
        CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Medya";
        ViewData["Nav"] = "media";
        ViewData["AltMissingFilter"] = altMissing == true;
        var assets = await library.ListAsync(cancellationToken).ConfigureAwait(false);
        var missing = await altInventory.ListMissingAltAsync(cancellationToken).ConfigureAwait(false);
        ViewData["AltMissingCount"] = missing.Count;
        if (altMissing == true)
            assets = missing;
        return View(assets);
    }
}
