using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace codeislife.Zest.Web.Admin.Auth;

/// <summary>
/// Cookie tabanlı Admin kimlik stub'ı + yüzey capability policy'leri.
/// Prod IdP / ASP.NET Identity zorunlu değil (MVP); Staff≠Audience OUT.
/// </summary>
public static class ZestAdminAuthExtensions
{
    public const string CookieScheme = "ZestAdminCookie";

    private static readonly (string Policy, string Permission)[] CapabilityPolicies =
    [
        (ZestAuthPolicies.CanEdit, ZestPermissions.Edit),
        (ZestAuthPolicies.CanPublish, ZestPermissions.Publish),
        (ZestAuthPolicies.CanManageMedia, ZestPermissions.Media),
        (ZestAuthPolicies.CanManageForms, ZestPermissions.Forms),
        (ZestAuthPolicies.CanManageContentTypes, ZestPermissions.ContentTypes),
        (ZestAuthPolicies.CanManagePanes, ZestPermissions.Panes),
        (ZestAuthPolicies.CanRunUpdates, ZestPermissions.Updates)
    ];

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

                // Admin API: 401/403 JSON-friendly; Razor shell: login/denied redirect.
                options.Events.OnRedirectToLogin = context =>
                {
                    if (IsAdminApi(context.Request.Path))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (IsAdminApi(context.Request.Path))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });

        services.AddAuthorization(options =>
        {
            foreach (var (policyName, permission) in CapabilityPolicies)
                options.AddPolicy(policyName, CreateCapabilityPolicy(permission));
        });

        return services;
    }

    private static Action<AuthorizationPolicyBuilder> CreateCapabilityPolicy(string permission) =>
        policy => policy.RequireAuthenticatedUser()
            .AddAuthenticationSchemes(CookieScheme)
            .RequireClaim(ZestClaimTypes.Permission, permission);

    private static bool IsAdminApi(PathString path) =>
        path.StartsWithSegments("/admin/api", StringComparison.OrdinalIgnoreCase);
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
