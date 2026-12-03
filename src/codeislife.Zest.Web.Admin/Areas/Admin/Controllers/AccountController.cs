using codeislife.Zest.Core.Auth;
using codeislife.Zest.Web.Admin.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Cookie login/logout stub — capability claim'leri cookie'de (prod IdP OUT).</summary>
[Area("Admin")]
[Route("admin/account")]
public sealed class AccountController(IZestAdminUserStore users) : Controller
{
    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(SafeReturnUrl(returnUrl));

        ViewData["Title"] = "Giriş";
        ViewData["ReturnUrl"] = SafeReturnUrl(returnUrl);
        return View();
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        string userName,
        string password,
        string? returnUrl = null,
        bool rememberMe = true)
    {
        ViewData["Title"] = "Giriş";
        ViewData["ReturnUrl"] = SafeReturnUrl(returnUrl);

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı ve parola gerekli.");
            return View();
        }

        if (!users.ValidateCredentials(userName, password, out var user) || user is null)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya parola hatalı.");
            return View();
        }

        await ZestAdminAuthExtensions.SignInAsync(HttpContext, user, rememberMe).ConfigureAwait(false);
        return LocalRedirect(SafeReturnUrl(returnUrl));
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await ZestAdminAuthExtensions.SignOutAsync(HttpContext).ConfigureAwait(false);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet("denied")]
    public IActionResult Denied()
    {
        ViewData["Title"] = "Yetki yok";
        return View();
    }

    private static string SafeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
            return "/admin";

        if (!returnUrl.StartsWith('/'))
            return "/admin";

        if (returnUrl.StartsWith("//", StringComparison.Ordinal))
            return "/admin";

        return returnUrl;
    }
}
