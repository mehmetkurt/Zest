using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Modules.Contents.Admin.Media;
using codeislife.Zest.Modules.Contents.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Modules.Contents.Admin.Controllers;

/// <summary>
/// Schema-driven katalog CRUD — birincil yüzey <c>/admin/catalog/{alias}</c> (Contents Feature).
/// Tip-özel <c>/admin/products|…</c> thin redirect; menü satırları bu yola gider.
/// Full CPT UI / field marketplace OUT.
/// </summary>
[Area("Admin")]
[Route("admin/catalog/{alias}")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class CatalogAdminController(
    IContentTypeRegistry registry,
    ICatalogStore catalog,
    IMediaAltInventory altInventory) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string alias, CancellationToken cancellationToken)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        ViewData["Title"] = type.Name;
        ViewData["Nav"] = ResolveNavKey(type.Alias);
        ViewData["CanPublish"] = User.CanPublish();
        var items = await catalog
            .ListAsync(type.Alias, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        return View(new CatalogAdminListModel { ContentType = type, Items = items });
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(string alias, CancellationToken cancellationToken)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        ViewData["Title"] = $"Yeni {type.Name}";
        ViewData["Nav"] = ResolveNavKey(type.Alias);
        ViewData["CanPublish"] = User.CanPublish();
        await LoadCategoryOptionsIfNeededAsync(type, cancellationToken).ConfigureAwait(false);
        return View(new CatalogAdminListModel { ContentType = type, Items = [] });
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string alias,
        string title,
        string? slug,
        bool publish = false,
        CancellationToken cancellationToken = default)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Başlık gerekli.";
            return RedirectToAction(nameof(Create), new { alias = type.Alias });
        }

        if (publish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Create), new { alias = type.Alias });
        }

        var wantPublish = publish && User.CanPublish();
        if (!await CatalogMediaAltPublishGuard.TryAllowAsync(this, altInventory, wantPublish, cancellationToken)
                .ConfigureAwait(false))
            return RedirectToAction(nameof(Create), new { alias = type.Alias });

        try
        {
            var created = await catalog.CreateAsync(
                    new CatalogEntryInput
                    {
                        ContentTypeAlias = type.Alias,
                        Title = title,
                        Slug = slug,
                        Publish = wantPublish,
                        Values = CollectFieldValues(type)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Kayıt oluşturuldu: {created.Title}";
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id = created.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Create), new { alias = type.Alias });
        }
    }

    [HttpGet("detail/{id:guid}")]
    public async Task<IActionResult> Detail(string alias, Guid id, CancellationToken cancellationToken)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        var item = await catalog.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (item is null
            || !string.Equals(item.ContentTypeAlias, type.Alias, StringComparison.OrdinalIgnoreCase))
            return NotFound();

        ViewData["Title"] = item.Title;
        ViewData["Nav"] = ResolveNavKey(type.Alias);
        ViewData["CanPublish"] = User.CanPublish();
        await LoadCategoryOptionsIfNeededAsync(type, cancellationToken).ConfigureAwait(false);
        return View(new CatalogAdminDetailModel { ContentType = type, Entry = item });
    }

    [HttpPost("detail/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        string alias,
        Guid id,
        string title,
        string? slug,
        bool? publish = null,
        CancellationToken cancellationToken = default)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Başlık gerekli.";
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id });
        }

        var wantPublish = publish == true;
        if (wantPublish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id });
        }

        if (!await CatalogMediaAltPublishGuard
                .TryAllowAsync(this, altInventory, wantPublish && User.CanPublish(), cancellationToken)
                .ConfigureAwait(false))
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id });

        try
        {
            var updated = await catalog.UpdateAsync(
                    id,
                    new CatalogEntryInput
                    {
                        ContentTypeAlias = type.Alias,
                        Title = title,
                        Slug = slug,
                        Publish = User.CanPublish() ? wantPublish : null,
                        Values = CollectFieldValues(type)
                    },
                    cancellationToken)
                .ConfigureAwait(false);

            if (updated is null)
                return NotFound();

            TempData["Message"] = "Kayıt kaydedildi.";
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Detail), new { alias = type.Alias, id });
        }
    }

    [HttpPost("delete/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string alias, Guid id, CancellationToken cancellationToken)
    {
        var type = await ResolveCatalogTypeAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null)
            return NotFound();

        var item = await catalog.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (item is null
            || !string.Equals(item.ContentTypeAlias, type.Alias, StringComparison.OrdinalIgnoreCase))
            return NotFound();

        await catalog.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        TempData["Message"] = "Kayıt silindi.";
        return RedirectToAction(nameof(Index), new { alias = type.Alias });
    }

    private async Task<ContentTypeDocument?> ResolveCatalogTypeAsync(
        string alias,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(alias))
            return null;

        var type = await registry.GetByAliasAsync(alias, cancellationToken).ConfigureAwait(false);
        if (type is null || type.UsesCanvas)
            return null;

        return type;
    }

    /// <summary>Sistem katalog alias → menü navKey; özel CT → content-types.</summary>
    private static string ResolveNavKey(string alias) =>
        alias.ToLowerInvariant() switch
        {
            ZestCatalogAliases.Product => "products",
            ZestCatalogAliases.ProductCategory => "product-categories",
            ZestCatalogAliases.Project => "projects",
            ZestCatalogAliases.Article => "articles",
            _ => "content-types"
        };

    private async Task LoadCategoryOptionsIfNeededAsync(
        ContentTypeDocument type,
        CancellationToken cancellationToken)
    {
        var needsCategory = type.Fields.Any(f =>
            string.Equals(f.Key, ZestCatalogFieldKeys.CategorySlug, StringComparison.OrdinalIgnoreCase));
        if (!needsCategory)
            return;

        var categories = await catalog
            .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: false, cancellationToken)
            .ConfigureAwait(false);
        ViewData["CategoryOptions"] = categories;
    }

    private IReadOnlyDictionary<string, string?> CollectFieldValues(ContentTypeDocument type)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in type.Fields)
        {
            if (field.FieldKind == ContentTypeFieldKind.Boolean)
            {
                values[field.Key] = Request.Form.ContainsKey(field.Key) ? "true" : "false";
                continue;
            }

            values[field.Key] = Request.Form[field.Key].FirstOrDefault();
        }

        return values;
    }
}
