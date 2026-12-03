namespace codeislife.Zest.Core.Auth;

/// <summary>
/// OpenID Connect IdP ayarları (<c>Zest:Auth:OpenIdConnect</c>).
/// Canlı Authority/ClientId yalnız <see cref="ZestAuthMode.OpenIdConnect"/> seçilince zorunlu;
/// CookieStub varsayılanında boş bırakılabilir.
/// </summary>
public sealed class ZestOpenIdConnectOptions
{
    /// <summary>IdP authority (ör. <c>https://login.example.com/</c>).</summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>OAuth client id.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>OAuth client secret (opsiyonel; public client için boş).</summary>
    public string? ClientSecret { get; set; }

    /// <summary>OIDC callback path (varsayılan <c>/signin-oidc</c>).</summary>
    public string CallbackPath { get; set; } = "/signin-oidc";

    /// <summary>OIDC signed-out callback (varsayılan <c>/signout-callback-oidc</c>).</summary>
    public string SignedOutCallbackPath { get; set; } = "/signout-callback-oidc";

    /// <summary>İstenen scope'lar.</summary>
    public string[] Scopes { get; set; } = ["openid", "profile", "email"];

    /// <summary>UserInfo endpoint'ten claim çek.</summary>
    public bool GetClaimsFromUserInfoEndpoint { get; set; } = true;

    /// <summary>Access/id token sakla (API çağrıları için; MVP genelde false).</summary>
    public bool SaveTokens { get; set; }

    /// <summary>Rol claim tipi (eşleme kaynağı; varsayılan <c>role</c>).</summary>
    public string RoleClaimType { get; set; } = "role";

    /// <summary>Ad claim tipi (varsayılan <c>name</c>).</summary>
    public string NameClaimType { get; set; } = "name";
}
