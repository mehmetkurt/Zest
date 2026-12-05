using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Web.Admin.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Ürün katalog CRUD — DataTable liste + ayrı create + detay (<c>zest.content-types</c>).</summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class ProductsController(ICatalogStore catalog, IMediaAltInventory altInventory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Ürünler";
        ViewData["Nav"] = "products";
        ViewData["CanPublish"] = User.CanPublish();
        var items = await catalog
            .ListAsync(ZestCatalogAliases.Product, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Yeni ürün";
        ViewData["Nav"] = "products";
        ViewData["CanPublish"] = User.CanPublish();
        await LoadCategoryOptionsAsync(cancellationToken).ConfigureAwait(false);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string title,
        string? slug,
        string? summary,
        string? body,
        string? categorySlug,
        string? sku,
        string? price,
        bool showPrice = false,
        string? specsJson = null,
        string? image = null,
        string? galleryJson = null,
        string? ogImage = null,
        string? relatedProductSlugs = null,
        string? pdfUrl = null,
        string? videoUrl = null,
        string? seoTitle = null,
        string? seoDescription = null,
        string? sortOrder = null,
        bool publish = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Ürün adı gerekli.";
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
                        ContentTypeAlias = ZestCatalogAliases.Product,
                        Title = title,
                        Slug = slug,
                        Publish = wantPublishCreate,
                        Values = BuildValues(
                            summary, body, categorySlug, sku, price, showPrice,
                            specsJson, image, galleryJson, ogImage,
                            relatedProductSlugs, pdfUrl, videoUrl, seoTitle, seoDescription, sortOrder)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Ürün oluşturuldu: {created.Title}";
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
        if (item is null || item.ContentTypeAlias != ZestCatalogAliases.Product)
            return NotFound();

        ViewData["Title"] = item.Title;
        ViewData["Nav"] = "products";
        ViewData["CanPublish"] = User.CanPublish();
        await LoadCategoryOptionsAsync(cancellationToken).ConfigureAwait(false);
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
        string? categorySlug,
        string? sku,
        string? price,
        bool showPrice = false,
        string? specsJson = null,
        string? image = null,
        string? galleryJson = null,
        string? ogImage = null,
        string? relatedProductSlugs = null,
        string? pdfUrl = null,
        string? videoUrl = null,
        string? seoTitle = null,
        string? seoDescription = null,
        string? sortOrder = null,
        bool? publish = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Ürün adı gerekli.";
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
                        ContentTypeAlias = ZestCatalogAliases.Product,
                        Title = title,
                        Slug = slug,
                        Publish = User.CanPublish() ? wantPublish : null,
                        Values = BuildValues(
                            summary, body, categorySlug, sku, price, showPrice,
                            specsJson, image, galleryJson, ogImage,
                            relatedProductSlugs, pdfUrl, videoUrl, seoTitle, seoDescription, sortOrder)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            if (updated is null)
                return NotFound();

            TempData["Message"] = "Ürün kaydedildi.";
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
        TempData["Message"] = "Ürün silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoryOptionsAsync(CancellationToken cancellationToken)
    {
        var categories = await catalog
            .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        ViewData["CategoryOptions"] = categories;
    }

    private static IReadOnlyDictionary<string, string?> BuildValues(
        string? summary,
        string? body,
        string? categorySlug,
        string? sku,
        string? price,
        bool showPrice,
        string? specsJson,
        string? image,
        string? galleryJson,
        string? ogImage,
        string? relatedProductSlugs,
        string? pdfUrl,
        string? videoUrl,
        string? seoTitle,
        string? seoDescription,
        string? sortOrder) => new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
    {
        [ZestCatalogFieldKeys.Summary] = summary,
        [ZestCatalogFieldKeys.Body] = body,
        [ZestCatalogFieldKeys.CategorySlug] = categorySlug,
        [ZestCatalogFieldKeys.Sku] = sku,
        [ZestCatalogFieldKeys.Price] = price,
        [ZestCatalogFieldKeys.ShowPrice] = showPrice ? "true" : "false",
        [ZestCatalogFieldKeys.SpecsJson] = specsJson,
        [ZestCatalogFieldKeys.Image] = image,
        [ZestCatalogFieldKeys.GalleryJson] = galleryJson,
        [ZestCatalogFieldKeys.OgImage] = ogImage,
        [ZestCatalogFieldKeys.RelatedProductSlugs] = relatedProductSlugs,
        [ZestCatalogFieldKeys.PdfUrl] = pdfUrl,
        [ZestCatalogFieldKeys.VideoUrl] = videoUrl,
        [ZestCatalogFieldKeys.SeoTitle] = seoTitle,
        [ZestCatalogFieldKeys.SeoDescription] = seoDescription,
        [ZestCatalogFieldKeys.SortOrder] = sortOrder
    };
}
