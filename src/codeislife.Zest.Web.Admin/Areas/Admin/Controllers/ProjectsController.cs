using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Web.Admin.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Proje katalog CRUD — DataTable liste + detay (<c>project</c> CT).</summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class ProjectsController(ICatalogStore catalog, IMediaAltInventory altInventory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Projeler";
        ViewData["Nav"] = "projects";
        ViewData["CanPublish"] = User.CanPublish();
        var items = await catalog
            .ListAsync(ZestCatalogAliases.Project, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni proje";
        ViewData["Nav"] = "projects";
        ViewData["CanPublish"] = User.CanPublish();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string title,
        string? slug,
        string? summary,
        string? body,
        string? image = null,
        string? galleryJson = null,
        string? pdfUrl = null,
        string? seoTitle = null,
        string? seoDescription = null,
        string? sortOrder = null,
        bool publish = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Proje adı gerekli.";
            return RedirectToAction(nameof(Create));
        }

        if (publish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Create));
        }

        var wantPublishCreate = publish && User.CanPublish();
        if (!await MediaAltPublishGuard.TryAllowAsync(this, altInventory, wantPublishCreate, cancellationToken)
                .ConfigureAwait(false))
            return RedirectToAction(nameof(Create));

        try
        {
            var created = await catalog.CreateAsync(
                    new CatalogEntryInput
                    {
                        ContentTypeAlias = ZestCatalogAliases.Project,
                        Title = title,
                        Slug = slug,
                        Publish = wantPublishCreate,
                        Values = BuildValues(summary, body, image, galleryJson, pdfUrl, seoTitle, seoDescription, sortOrder)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Proje oluşturuldu: {created.Title}";
            return RedirectToAction(nameof(Detail), new { id = created.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Create));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id, CancellationToken cancellationToken)
    {
        var item = await catalog.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (item is null || item.ContentTypeAlias != ZestCatalogAliases.Project)
            return NotFound();

        ViewData["Title"] = item.Title;
        ViewData["Nav"] = "projects";
        ViewData["CanPublish"] = User.CanPublish();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        Guid id,
        string title,
        string? slug,
        string? summary,
        string? body,
        string? image = null,
        string? galleryJson = null,
        string? pdfUrl = null,
        string? seoTitle = null,
        string? seoDescription = null,
        string? sortOrder = null,
        bool? publish = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Proje adı gerekli.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var wantPublish = publish == true;
        if (wantPublish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Detail), new { id });
        }

        if (!await MediaAltPublishGuard
                .TryAllowAsync(this, altInventory, wantPublish && User.CanPublish(), cancellationToken)
                .ConfigureAwait(false))
            return RedirectToAction(nameof(Detail), new { id });

        try
        {
            var updated = await catalog.UpdateAsync(
                    id,
                    new CatalogEntryInput
                    {
                        ContentTypeAlias = ZestCatalogAliases.Project,
                        Title = title,
                        Slug = slug,
                        Publish = User.CanPublish() ? wantPublish : null,
                        Values = BuildValues(summary, body, image, galleryJson, pdfUrl, seoTitle, seoDescription, sortOrder)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            if (updated is null)
                return NotFound();

            TempData["Message"] = "Proje kaydedildi.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await catalog.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        TempData["Message"] = "Proje silindi.";
        return RedirectToAction(nameof(Index));
    }

    private static IReadOnlyDictionary<string, string?> BuildValues(
        string? summary,
        string? body,
        string? image,
        string? galleryJson,
        string? pdfUrl,
        string? seoTitle,
        string? seoDescription,
        string? sortOrder) => new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
    {
        [ZestCatalogFieldKeys.Summary] = summary,
        [ZestCatalogFieldKeys.Body] = body,
        [ZestCatalogFieldKeys.Image] = image,
        [ZestCatalogFieldKeys.GalleryJson] = galleryJson,
        [ZestCatalogFieldKeys.PdfUrl] = pdfUrl,
        [ZestCatalogFieldKeys.SeoTitle] = seoTitle,
        [ZestCatalogFieldKeys.SeoDescription] = seoDescription,
        [ZestCatalogFieldKeys.SortOrder] = sortOrder
    };
}
