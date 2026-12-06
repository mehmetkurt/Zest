using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Modules.Studio.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Studio.Admin.Controllers;

/// <summary>
/// Page Studio Admin hub — Feature durumu + sayfa düzenlemeye deep-link.
/// Asıl designer <c>#zest-canvas</c> island (<c>data-studio=1</c>); shared <see cref="ZestCanvasPackage"/>.
/// </summary>
[Area("Admin")]
[Route("admin/studio")]
[Authorize(Policy = ZestAuthPolicies.CanEdit)]
public sealed class StudioController(
    IZestFeatureRegistry features,
    IServiceProvider services) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Sayfa stüdyosu";
        ViewData["Nav"] = "studio";

        var feature = features.GetFeature("Zest.Studio");
        var marker = services.GetService<IZestStudioFeatureMarker>();
        var model = new StudioAdminViewModel
        {
            FeatureId = feature?.Manifest.Id ?? "Zest.Studio",
            FeatureName = feature?.Manifest.Name ?? "Page Studio",
            Version = feature?.Manifest.Version ?? "—",
            IsRegistered = feature is not null,
            IsActive = marker?.IsActive == true && ZestStudioAvailability.IsMountEnabled(features),
            PagesUrl = "/admin/pages",
            CanvasPackage = ZestCanvasPackage.Name,
            CanvasVersion = ZestCanvasPackage.Version,
        };

        return View(model);
    }

    [HttpGet("pages/{pageId:guid}")]
    public IActionResult EditPage(Guid pageId) =>
        Redirect($"/admin/pages/{pageId:D}/edit");
}
