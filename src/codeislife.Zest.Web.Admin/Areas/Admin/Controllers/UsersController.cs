using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Admin kullanıcı yönetimi — CookieStub store CRUD / davet / yetki.
/// OIDC: IdP birincil (yazma kapalı). AspNetIdentity: host UserManager wiring birincil.
/// Paralel auth yok.
/// </summary>
[Area("Admin")]
[Route("admin/settings/users")]
[Authorize(Policy = ZestAuthPolicies.CanManageUsers)]
public sealed class UsersController(
    IZestAdminUserStore users,
    IOptions<ZestAuthOptions> authOptions) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Kullanıcılar";
        ViewData["Nav"] = "settings-users";

        var mode = authOptions.Value.Mode;
        var model = new UsersAdminViewModel
        {
            AuthMode = mode,
            CanMutate = mode is ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity,
            ModeNotice = mode switch
            {
                ZestAuthMode.CookieStub =>
                    "CookieStub: kullanıcılar bu depoda (in-memory seed + CRUD). Canlı IdP gerekmez.",
                ZestAuthMode.OpenIdConnect =>
                    "OpenIdConnect: kullanıcılar IdP’de yönetilir. Bu liste teşhis/store stub’ıdır; yazma kapalı.",
                ZestAuthMode.AspNetIdentity =>
                    "AspNetIdentity: UserManager + EF store (HostWiringComplete). Seed admin/editor; CRUD bu yüzeyden.",
                _ => "Bilinmeyen auth modu."
            },
            Users = users.ListUsers()
                .Select(u => new UserAdminRow
                {
                    UserName = u.UserName,
                    DisplayName = u.DisplayName,
                    Permissions = u.Permissions,
                    IsEnabled = u.IsEnabled
                })
                .ToList(),
            AllPermissions = ZestPermissions.All,
            HygieneNote = mode == ZestAuthMode.AspNetIdentity
                ? "Identity: parola ve kilitleme appsettings’ten; varsayılan seed şifreleri non-Dev’de değiştirin; disable=lockout; reset=Update şifre."
                : null
        };
        return View(model);
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        string userName,
        string displayName,
        string password,
        string[]? permissions)
    {
        if (!EnsureLocalUserMutable())
            return RedirectToAction(nameof(Index));

        try
        {
            users.CreateUser(new ZestAdminUserCreateInput
            {
                UserName = userName,
                DisplayName = displayName,
                Password = password,
                Permissions = permissions ?? []
            });
            TempData["Message"] = $"Kullanıcı davet edildi: {userName.Trim()}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("update")]
    [ValidateAntiForgeryToken]
    public IActionResult Update(
        string userName,
        string displayName,
        string? password,
        string[]? permissions)
    {
        if (!EnsureLocalUserMutable())
            return RedirectToAction(nameof(Index));

        try
        {
            var ok = users.UpdateUser(userName, new ZestAdminUserUpdateInput
            {
                DisplayName = displayName,
                Password = password,
                Permissions = permissions ?? []
            });
            TempData[ok ? "Message" : "Error"] = ok
                ? $"Kullanıcı güncellendi: {userName}"
                : $"Kullanıcı bulunamadı: {userName}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("delete")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string userName)
    {
        if (!EnsureLocalUserMutable())
            return RedirectToAction(nameof(Index));

        if (string.Equals(User.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Oturumdaki kullanıcı silinemez.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var ok = users.DeleteUser(userName);
            TempData[ok ? "Message" : "Error"] = ok
                ? $"Kullanıcı silindi: {userName}"
                : $"Kullanıcı bulunamadı: {userName}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("set-enabled")]
    [ValidateAntiForgeryToken]
    public IActionResult SetEnabled(string userName, bool enabled)
    {
        if (!EnsureLocalUserMutable())
            return RedirectToAction(nameof(Index));

        if (string.Equals(User.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase) && !enabled)
        {
            TempData["Error"] = "Oturumdaki kullanıcı kapatılamaz.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var ok = users.SetUserEnabled(userName, enabled);
            TempData[ok ? "Message" : "Error"] = ok
                ? (enabled ? $"Kullanıcı açıldı: {userName}" : $"Kullanıcı kapatıldı: {userName}")
                : $"Kullanıcı bulunamadı: {userName}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private bool EnsureLocalUserMutable()
    {
        if (authOptions.Value.Mode is ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity)
            return true;

        TempData["Error"] = "Bu auth modunda kullanıcı yazma kapalı — IdP birincildir.";
        return false;
    }
}

/// <summary>Kullanıcı yönetimi view modeli.</summary>
public sealed class UsersAdminViewModel
{
    public required ZestAuthMode AuthMode { get; init; }
    public required bool CanMutate { get; init; }
    public required string ModeNotice { get; init; }
    public required IReadOnlyList<UserAdminRow> Users { get; init; }
    public required IReadOnlyList<string> AllPermissions { get; init; }
    public string? HygieneNote { get; init; }
}

/// <summary>Kullanıcı satırı (şifre yok).</summary>
public sealed class UserAdminRow
{
    public required string UserName { get; init; }
    public required string DisplayName { get; init; }
    public required IReadOnlyList<string> Permissions { get; init; }
    public required bool IsEnabled { get; init; }
}
