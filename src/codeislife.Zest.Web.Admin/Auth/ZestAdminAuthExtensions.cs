using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using codeislife.Zest.Infrastructure.Auth.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace codeislife.Zest.Web.Admin.Auth;

/// <summary>
/// Admin kimlik iskeleti: varsayılan cookie stub; yapılandırılabilir OpenID Connect / ASP.NET Identity.
/// <c>zest.*</c> capability policy'leri tüm modlarda korunur. Canlı IdP credential CookieStub için gerekmez.
/// Staff≠Audience full product OUT.
/// </summary>
public static class ZestAdminAuthExtensions
{
    public const string CookieScheme = "ZestAdminCookie";
    public const string OpenIdConnectScheme = OpenIdConnectDefaults.AuthenticationScheme;

    private static readonly (string Policy, string Permission)[] CapabilityPolicies =
    [
        (ZestAuthPolicies.CanEdit, ZestPermissions.Edit),
        (ZestAuthPolicies.CanPublish, ZestPermissions.Publish),
        (ZestAuthPolicies.CanManageMedia, ZestPermissions.Media),
        (ZestAuthPolicies.CanManageForms, ZestPermissions.Forms),
        (ZestAuthPolicies.CanManageContentTypes, ZestPermissions.ContentTypes),
        (ZestAuthPolicies.CanManagePanes, ZestPermissions.Panes),
        (ZestAuthPolicies.CanRunUpdates, ZestPermissions.Updates),
        (ZestAuthPolicies.CanManageSettings, ZestPermissions.Settings),
        (ZestAuthPolicies.CanManageUsers, ZestPermissions.Users)
    ];

    /// <summary>
    /// <c>Zest:Auth</c> okuyarak cookie stub (varsayılan), OIDC veya Identity iskeletini kaydeder.
    /// </summary>
    public static IServiceCollection AddZestAdminAuth(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<ZestAuthOptions>(configuration.GetSection(ZestAuthOptions.SectionName));
        services.AddSingleton<IZestPermissionClaimMapper, ConfigurableZestPermissionClaimMapper>();
        services.AddSingleton<IClaimsTransformation, ZestPermissionClaimsTransformation>();

        var authOptions = configuration.GetSection(ZestAuthOptions.SectionName).Get<ZestAuthOptions>()
            ?? new ZestAuthOptions();
        authOptions.Validate();

        return authOptions.Mode switch
        {
            ZestAuthMode.CookieStub => AddCookieStubAuth(services),
            ZestAuthMode.OpenIdConnect => AddOpenIdConnectAuth(services, authOptions),
            ZestAuthMode.AspNetIdentity => AddAspNetIdentityHostAuth(services, configuration, authOptions),
            _ => throw new InvalidOperationException($"Desteklenmeyen Zest:Auth:Mode: {authOptions.Mode}")
        };
    }

    /// <summary>Geriye dönük: yapılandırma yoksa cookie stub + varsayılan options.</summary>
    public static IServiceCollection AddZestAdminAuth(this IServiceCollection services)
    {
        services.Configure<ZestAuthOptions>(_ => { });
        services.AddSingleton<IZestPermissionClaimMapper, ConfigurableZestPermissionClaimMapper>();
        services.AddSingleton<IClaimsTransformation, ZestPermissionClaimsTransformation>();
        return AddCookieStubAuth(services);
    }

    private static IServiceCollection AddCookieStubAuth(IServiceCollection services)
    {
        services.AddSingleton<IZestAdminUserStore, StubZestAdminUserStore>();

        services.AddAuthentication(CookieScheme)
            .AddCookie(CookieScheme, ConfigureAdminCookie);

        AddCapabilityAuthorization(services, CookieScheme);
        return services;
    }

    private static IServiceCollection AddOpenIdConnectAuth(
        IServiceCollection services,
        ZestAuthOptions authOptions)
    {
        // Stub store OIDC modunda login formu için kullanılmaz; test/teşhis için kayıtlı kalabilir.
        services.AddSingleton<IZestAdminUserStore, StubZestAdminUserStore>();

        var oidc = authOptions.OpenIdConnect;

        services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieScheme;
                options.DefaultChallengeScheme = OpenIdConnectScheme;
                options.DefaultSignOutScheme = OpenIdConnectScheme;
            })
            .AddCookie(CookieScheme, ConfigureAdminCookie)
            .AddOpenIdConnect(OpenIdConnectScheme, options =>
            {
                options.Authority = oidc.Authority.TrimEnd('/');
                options.ClientId = oidc.ClientId;
                if (!string.IsNullOrWhiteSpace(oidc.ClientSecret))
                    options.ClientSecret = oidc.ClientSecret;

                options.CallbackPath = oidc.CallbackPath;
                options.SignedOutCallbackPath = oidc.SignedOutCallbackPath;
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.SaveTokens = oidc.SaveTokens;
                options.GetClaimsFromUserInfoEndpoint = oidc.GetClaimsFromUserInfoEndpoint;
                options.MapInboundClaims = false;
                options.TokenValidationParameters.NameClaimType = oidc.NameClaimType;
                options.TokenValidationParameters.RoleClaimType = oidc.RoleClaimType;
                options.SignInScheme = CookieScheme;

                options.Scope.Clear();
                foreach (var scope in oidc.Scopes.Where(s => !string.IsNullOrWhiteSpace(s)))
                    options.Scope.Add(scope);

                options.Events = new OpenIdConnectEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal is null)
                            return Task.CompletedTask;

                        var mapper = context.HttpContext.RequestServices
                            .GetRequiredService<IZestPermissionClaimMapper>();
                        context.Principal = mapper.EnrichWithPermissions(context.Principal);
                        return Task.CompletedTask;
                    }
                };
            });

        AddCapabilityAuthorization(services, CookieScheme);
        return services;
    }

    private static IServiceCollection AddAspNetIdentityHostAuth(
        IServiceCollection services,
        IConfiguration configuration,
        ZestAuthOptions authOptions)
    {
        // Validate() HostWiringComplete=true zorunlu; IdentityStore ile A/B path.
        services.AddZestIdentityStore(
            configuration,
            authOptions.AspNetIdentity,
            authOptions.IdentityStore);

        if (authOptions.IdentityStore == ZestIdentityStoreKind.Mongo)
        {
            // Path B — document store + cookie (SignInManager yok).
            services.AddAuthentication(CookieScheme)
                .AddCookie(CookieScheme, ConfigureAdminCookie);
            AddCapabilityAuthorization(services, CookieScheme);
            return services;
        }

        // Path A — EF Identity + ApplicationScheme cookie.
        services.ConfigureApplicationCookie(ConfigureAdminCookie);
        AddCapabilityAuthorization(services, IdentityConstants.ApplicationScheme);
        return services;
    }

    private static void ConfigureAdminCookie(CookieAuthenticationOptions options)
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
    }

    private static void AddCapabilityAuthorization(IServiceCollection services, string authenticationScheme)
    {
        services.AddAuthorization(options =>
        {
            foreach (var (policyName, permission) in CapabilityPolicies)
            {
                options.AddPolicy(policyName, policy =>
                    policy.RequireAuthenticatedUser()
                        .AddAuthenticationSchemes(authenticationScheme)
                        .RequireClaim(ZestClaimTypes.Permission, permission));
            }
        });
    }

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

    public static async Task SignOutAsync(HttpContext httpContext)
    {
        var mode = httpContext.RequestServices.GetService<IOptions<ZestAuthOptions>>()?.Value.Mode
            ?? ZestAuthMode.CookieStub;

        if (mode == ZestAuthMode.OpenIdConnect)
        {
            await httpContext.SignOutAsync(CookieScheme).ConfigureAwait(false);
            await httpContext.SignOutAsync(OpenIdConnectScheme).ConfigureAwait(false);
            return;
        }

        if (mode == ZestAuthMode.AspNetIdentity)
        {
            var identityStore = httpContext.RequestServices.GetService<IOptions<ZestAuthOptions>>()
                ?.Value.IdentityStore ?? ZestIdentityStoreKind.Relational;
            if (identityStore == ZestIdentityStoreKind.Mongo)
            {
                await httpContext.SignOutAsync(CookieScheme).ConfigureAwait(false);
                return;
            }

            await httpContext.SignOutAsync(IdentityConstants.ApplicationScheme)
                .ConfigureAwait(false);
            return;
        }

        await httpContext.SignOutAsync(CookieScheme).ConfigureAwait(false);
    }

    /// <summary>OIDC challenge (Mode=OpenIdConnect).</summary>
    public static Task ChallengeOpenIdConnectAsync(HttpContext httpContext, string redirectUri) =>
        httpContext.ChallengeAsync(
            OpenIdConnectScheme,
            new AuthenticationProperties { RedirectUri = redirectUri });
}
