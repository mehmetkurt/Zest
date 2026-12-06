using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Modules.Studio;
using codeislife.Zest.Web.Admin.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Page Studio Admin hub — Feature durumu + sayfa düzenlemeye deep-link.
/// Asıl designer <c>#zest-canvas</c> island (data-studio=1). Feature id <c>Zest.Studio</c>.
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

public sealed class StudioAdminViewModel
{
    public required string FeatureId { get; init; }
    public required string FeatureName { get; init; }
    public required string Version { get; init; }
    public bool IsRegistered { get; init; }
    public bool IsActive { get; init; }
    public required string PagesUrl { get; init; }
    public required string CanvasPackage { get; init; }
    public required string CanvasVersion { get; init; }
}
