using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Canvas edit sayfası — <c>#zest-canvas</c> üzerinde React island mount.
/// </summary>
[Area("Admin")]
[Route("admin/pages")]
public sealed class PagesController : Controller
{
    [HttpGet("{pageId}/edit")]
    public IActionResult Edit(string pageId)
    {
        ViewData["PageId"] = pageId;
        return View();
    }
}
