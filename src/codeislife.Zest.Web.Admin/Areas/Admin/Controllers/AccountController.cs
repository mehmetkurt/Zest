using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth.Identity;
using codeislife.Zest.Web.Admin.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Admin login/logout — CookieStub form; OIDC challenge; AspNetIdentity SignInManager.
/// Capability claim'leri korunur; CookieStub varsayılan; Staff≠Audience OUT.
/// </summary>
[Area("Admin")]
[Route("admin/account")]
public sealed class AccountController(
    IZestAdminUserStore users,
    IOptions<ZestAuthOptions> authOptions) : Controller
{
    private readonly ZestAuthOptions _auth = authOptions.Value;

    [AllowAnonymous]
    [HttpGet("login")]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(SafeReturnUrl(returnUrl));

        if (_auth.Mode == ZestAuthMode.OpenIdConnect)
        {
            await ZestAdminAuthExtensions
                .ChallengeOpenIdConnectAsync(HttpContext, SafeReturnUrl(returnUrl))
                .ConfigureAwait(false);
            return new EmptyResult();
        }

        ViewData["Title"] = "Giriş";
        ViewData["ReturnUrl"] = SafeReturnUrl(returnUrl);
        ViewData["AuthMode"] = _auth.Mode.ToString();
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
        ViewData["AuthMode"] = _auth.Mode.ToString();

        if (_auth.Mode == ZestAuthMode.OpenIdConnect)
        {
            ModelState.AddModelError(
                string.Empty,
                "Form girişi OIDC modunda kapalı. GET /admin/account/login challenge kullanın.");
            return View();
        }

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı ve parola gerekli.");
            return View();
        }

        // Path A (Relational): SignInManager. Path B (Mongo): IZestAdminUserStore + cookie.
        if (_auth.Mode == ZestAuthMode.AspNetIdentity
            && _auth.IdentityStore == ZestIdentityStoreKind.Relational)
        {
            var identitySignIn = HttpContext.RequestServices
                .GetService<SignInManager<ZestIdentityUser>>();
            if (identitySignIn is null)
            {
                ModelState.AddModelError(string.Empty, "Identity SignInManager kayıtlı değil (HostWiringComplete?).");
                return View();
            }

            var result = await identitySignIn
                .PasswordSignInAsync(userName.Trim(), password, rememberMe, lockoutOnFailure: false)
                .ConfigureAwait(false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya parola hatalı.");
                return View();
            }

            return LocalRedirect(SafeReturnUrl(returnUrl));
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
        if (_auth.Mode == ZestAuthMode.AspNetIdentity
            && _auth.IdentityStore == ZestIdentityStoreKind.Relational)
        {
            var identitySignIn = HttpContext.RequestServices
                .GetService<SignInManager<ZestIdentityUser>>();
            if (identitySignIn is not null)
            {
                await identitySignIn.SignOutAsync().ConfigureAwait(false);
                return RedirectToAction(nameof(Login));
            }
        }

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
