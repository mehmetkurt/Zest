using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication;

namespace codeislife.Zest.Web.Admin.Auth;

/// <summary>
/// Cookie tabanlı Admin kimlik stub'ı + edit ≠ publish policy'leri.
/// Prod IdP / ASP.NET Identity zorunlu değil (MVP).
/// </summary>
public static class ZestAdminAuthExtensions
{
    public const string CookieScheme = "ZestAdminCookie";

    public static IServiceCollection AddZestAdminAuth(this IServiceCollection services)
    {
        services.AddSingleton<IZestAdminUserStore, StubZestAdminUserStore>();

        services.AddAuthentication(CookieScheme)
            .AddCookie(CookieScheme, options =>
            {
                options.Cookie.Name = "zest.admin";
                options.LoginPath = "/admin/account/login";
                options.AccessDeniedPath = "/admin/account/denied";
                options.LogoutPath = "/admin/account/logout";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(ZestAuthPolicies.CanEdit, policy =>
                policy.RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(CookieScheme)
                    .RequireClaim(ZestClaimTypes.Permission, ZestPermissions.Edit));

            options.AddPolicy(ZestAuthPolicies.CanPublish, policy =>
                policy.RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(CookieScheme)
                    .RequireClaim(ZestClaimTypes.Permission, ZestPermissions.Publish));
        });

        return services;
    }

    /// <summary>Stub kullanıcıdan cookie principal üretir.</summary>
    public static ClaimsPrincipal CreatePrincipal(ZestAdminUser user) =>
        ZestAdminPrincipalFactory.Create(user, CookieScheme);

    public static async Task SignInAsync(HttpContext httpContext, ZestAdminUser user, bool isPersistent = true)
    {
        var principal = CreatePrincipal(user);
        await httpContext.SignInAsync(
                CookieScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = isPersistent,
                    AllowRefresh = true
                })
            .ConfigureAwait(false);
    }

    public static Task SignOutAsync(HttpContext httpContext) =>
        httpContext.SignOutAsync(CookieScheme);
}
