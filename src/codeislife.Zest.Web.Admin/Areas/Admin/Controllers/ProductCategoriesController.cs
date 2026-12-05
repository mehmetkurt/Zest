using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Web.Admin.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Ürün kategorisi CRUD — DataTable liste + detay (<c>zest.content-types</c>).</summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class ProductCategoriesController(ICatalogStore catalog, IMediaAltInventory altInventory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Ürün kategorileri";
        ViewData["Nav"] = "product-categories";
        ViewData["CanPublish"] = User.CanPublish();
        var items = await catalog
            .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni kategori";
        ViewData["Nav"] = "product-categories";
        ViewData["CanPublish"] = User.CanPublish();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string title,
        string? slug,
        string? summary,
        string? image,
        string? sortOrder,
        string? seoTitle,
        string? seoDescription,
        bool publish = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Kategori adı gerekli.";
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
                        ContentTypeAlias = ZestCatalogAliases.ProductCategory,
                        Title = title,
                        Slug = slug,
                        Publish = wantPublishCreate,
                        Values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                        {
                            [ZestCatalogFieldKeys.Summary] = summary,
                            [ZestCatalogFieldKeys.Image] = image,
                            [ZestCatalogFieldKeys.SortOrder] = sortOrder,
                            [ZestCatalogFieldKeys.SeoTitle] = seoTitle,
                            [ZestCatalogFieldKeys.SeoDescription] = seoDescription
                        }
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Kategori oluşturuldu: {created.Title}";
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
        if (item is null || item.ContentTypeAlias != ZestCatalogAliases.ProductCategory)
            return NotFound();

        ViewData["Title"] = item.Title;
        ViewData["Nav"] = "product-categories";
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
        string? image,
        string? sortOrder,
        string? seoTitle,
        string? seoDescription,
        bool? publish = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Kategori adı gerekli.";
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
                        ContentTypeAlias = ZestCatalogAliases.ProductCategory,
                        Title = title,
                        Slug = slug,
                        Publish = User.CanPublish() ? wantPublish : null,
                        Values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                        {
                            [ZestCatalogFieldKeys.Summary] = summary,
                            [ZestCatalogFieldKeys.Image] = image,
                            [ZestCatalogFieldKeys.SortOrder] = sortOrder,
                            [ZestCatalogFieldKeys.SeoTitle] = seoTitle,
                            [ZestCatalogFieldKeys.SeoDescription] = seoDescription
                        }
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            if (updated is null)
                return NotFound();

            TempData["Message"] = "Kategori kaydedildi.";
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
        TempData["Message"] = "Kategori silindi.";
        return RedirectToAction(nameof(Index));
    }
}
