using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>ContentType registry stub — liste + kayıt (<c>zest.content-types</c>; full CPT UI değil).</summary>
[Area("Admin")]
[Route("admin/content-types")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class ContentTypesController(IContentTypeRegistry registry) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "İçerik tipleri";
        ViewData["Nav"] = "content-types";
        var types = await registry.ListAsync(cancellationToken).ConfigureAwait(false);
        return View(types);
    }

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        string alias,
        string name,
        string? description,
        bool usesCanvas = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(alias) || string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Alias ve ad gerekli.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var created = await registry.RegisterAsync(
                    alias,
                    name,
                    description,
                    usesCanvas,
                    fields: null,
                    cancellationToken)
                .ConfigureAwait(false);

            if (!created.UsesCanvas)
            {
                TempData["Message"] =
                    $"İçerik tipi kaydedildi: {created.Alias} — CRUD: /admin/catalog/{created.Alias}";
                return Redirect($"/admin/catalog/{created.Alias}");
            }

            TempData["Message"] = $"İçerik tipi kaydedildi: {created.Alias}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
