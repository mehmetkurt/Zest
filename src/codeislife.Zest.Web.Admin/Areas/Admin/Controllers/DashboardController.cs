using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Admin shell dashboard — boş iskelet (CRUD sonraki faz).
/// </summary>
[Area("Admin")]
public sealed class DashboardController : Controller
{
    public IActionResult Index() => View();
}
