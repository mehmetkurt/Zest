using codeislife.Zest.Core.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Medya kütüphanesi shell — picker + thumb varyant önizleme.</summary>
[Area("Admin")]
[Authorize]
public sealed class MediaController(IMediaLibrary library) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Medya";
        ViewData["Nav"] = "media";
        var assets = await library.ListAsync(cancellationToken).ConfigureAwait(false);
        return View(assets);
    }
}
