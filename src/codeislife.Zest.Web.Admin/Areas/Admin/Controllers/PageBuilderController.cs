using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Eski PageBuilder hub — Studio’ya yönlendirir (absorbe / geriye uyum).
/// </summary>
[Area("Admin")]
[Route("admin/page-builder")]
[Authorize(Policy = ZestAuthPolicies.CanEdit)]
public sealed class PageBuilderController : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index() => RedirectPermanent("/admin/studio");
}
