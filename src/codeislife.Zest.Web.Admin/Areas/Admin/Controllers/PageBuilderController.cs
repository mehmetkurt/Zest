using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.PageBuilder;
using codeislife.Zest.Web.Admin.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// PageBuilder Admin studio hub — Feature durumu + landed canvas yetenekleri; designer Contents edit’te.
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
        ViewData["Title"] = "Sayfa tasarımcısı";
        ViewData["Nav"] = "page-builder";

        var feature = features.GetFeature("Zest.PageBuilder");
        var model = new PageBuilderAdminViewModel
        {
            FeatureId = feature?.Manifest.Id ?? "Zest.PageBuilder",
            FeatureName = feature?.Manifest.Name ?? "PageBuilder",
            Version = feature?.Manifest.Version ?? "—",
            IsRegistered = feature is not null,
            IsActive = marker.IsActive,
            ContentsEditUrl = "/admin/pages",
            CanvasPackage = ZestCanvasPackage.Name,
            CanvasVersion = ZestCanvasPackage.Version,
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
    public required string CanvasPackage { get; init; }
    public required string CanvasVersion { get; init; }
}
