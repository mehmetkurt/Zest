using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.PageBuilder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// PageBuilder Admin stub — Faz 1. Mevcut <c>/admin/pages/{id}/edit</c> canvas’ına dokunmaz.
/// </summary>
[Area("Admin")]
[Route("admin/page-builder")]
[Authorize(Policy = ZestAuthPolicies.CanEdit)]
public sealed class PageBuilderController(
    IZestFeatureRegistry features,
    IPageBuilderFeatureMarker marker) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Page builder";
        ViewData["Nav"] = "page-builder";

        var feature = features.GetFeature("Zest.PageBuilder");
        var model = new PageBuilderAdminViewModel
        {
            FeatureId = feature?.Manifest.Id ?? "Zest.PageBuilder",
            FeatureName = feature?.Manifest.Name ?? "PageBuilder",
            Version = feature?.Manifest.Version ?? "—",
            IsRegistered = feature is not null,
            IsActive = marker.IsActive,
            ContentsEditUrl = "/admin/pages"
        };

        return View(model);
    }
}

public sealed class PageBuilderAdminViewModel
{
    public required string FeatureId { get; init; }
    public required string FeatureName { get; init; }
    public required string Version { get; init; }
    public bool IsRegistered { get; init; }
    public bool IsActive { get; init; }
    public required string ContentsEditUrl { get; init; }
}
