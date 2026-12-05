using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.ContentTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Thin redirect — birincil yüzey <c>/admin/catalog/product-category</c> (Faz D tek katalog).
/// </summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanManageContentTypes)]
public sealed class ProductCategoriesController : Controller
{
    private const string Alias = ZestCatalogAliases.ProductCategory;

    [HttpGet]
    [HttpPost]
    public IActionResult Index() => RedirectPermanent($"/admin/catalog/{Alias}");

    [HttpGet]
    [HttpPost]
    public IActionResult Create() => RedirectPermanent($"/admin/catalog/{Alias}/create");

    [HttpGet]
    [HttpPost]
    public IActionResult Detail(Guid id) =>
        RedirectPermanent($"/admin/catalog/{Alias}/detail/{id}");

    [HttpPost]
    public IActionResult Update(Guid id) =>
        RedirectPermanent($"/admin/catalog/{Alias}/detail/{id}");

    [HttpPost]
    public IActionResult Delete() => RedirectPermanent($"/admin/catalog/{Alias}");
}
