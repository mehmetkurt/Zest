using codeislife.Zest.Core.Canvas;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Canvas edit + draft preview sayfaları — React island mount ve PreviewHub token.
/// </summary>
[Area("Admin")]
[Route("admin/pages")]
public sealed class PagesController : Controller
{
    [HttpGet("{pageId}/edit")]
    public IActionResult Edit(string pageId)
    {
        var token = PreviewDraftTokens.FromPageId(pageId);
        ViewData["PageId"] = pageId;
        ViewData["DraftToken"] = token;
        ViewData["PreviewUrl"] = Url.Action(nameof(Preview), new { pageId, token })
            ?? $"/admin/pages/{pageId}/preview?token={Uri.EscapeDataString(token)}";
        return View();
    }

    /// <summary>Draft viewport — iframe / yeni pencere; SignalR ile editor senkronu.</summary>
    [HttpGet("{pageId}/preview")]
    public IActionResult Preview(string pageId, [FromQuery] string? token)
    {
        var draftToken = string.IsNullOrWhiteSpace(token)
            ? PreviewDraftTokens.FromPageId(pageId)
            : token.Trim();
        ViewData["PageId"] = pageId;
        ViewData["DraftToken"] = draftToken;
        ViewData["Title"] = "Draft önizleme";
        return View();
    }
}
