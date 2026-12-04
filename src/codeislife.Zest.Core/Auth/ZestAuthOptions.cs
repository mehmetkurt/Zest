namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Admin kimlik yapılandırması (<c>Zest:Auth</c>).
/// Varsayılan <see cref="ZestAuthMode.CookieStub"/> — canlı IdP kimlik bilgisi gerekmez.
/// OIDC / ASP.NET Identity seçenekleri yapılandırılabilir iskelet; zest.* capability korunur.
/// </summary>
public sealed class ZestAuthOptions
{
    public const string SectionName = "Zest:Auth";

    /// <summary>Kimlik modu (varsayılan cookie stub).</summary>
    public ZestAuthMode Mode { get; set; } = ZestAuthMode.CookieStub;

    /// <summary>
    /// AspNetIdentity store seçici — <see cref="ZestIdentityStoreKind.Relational"/> (EF)
    /// veya <see cref="ZestIdentityStoreKind.Mongo"/> (document). Varsayılan Relational.
    /// Installation wizard (sonraki faz) bu anahtarı yazacak; bugün appsettings / teşhis UI.
    /// </summary>
    public ZestIdentityStoreKind IdentityStore { get; set; } = ZestIdentityStoreKind.Relational;

    /// <summary>OpenID Connect IdP ayarları.</summary>
    public ZestOpenIdConnectOptions OpenIdConnect { get; set; } = new();

    /// <summary>ASP.NET Identity iskelet ayarları.</summary>
    public ZestAspNetIdentityOptions AspNetIdentity { get; set; } = new();

    /// <summary>
    /// Dış claim → <see cref="ZestPermissions"/> eşlemeleri (OIDC / Identity).
    /// CookieStub seed kullanıcıları doğrudan permission taşır; mapping opsiyonel.
    /// </summary>
    public List<ZestClaimMappingRule> ClaimMappings { get; set; } = [];

    /// <summary>
    /// Mode'a göre zorunlu alanları doğrular. CookieStub her zaman geçer.
    /// Canlı IdP credential'ı CookieStub için istenmez.
    /// </summary>
    public void Validate()
    {
        switch (Mode)
        {
            case ZestAuthMode.CookieStub:
                return;

            case ZestAuthMode.OpenIdConnect:
                if (string.IsNullOrWhiteSpace(OpenIdConnect.Authority))
                {
                    throw new InvalidOperationException(
                        "Zest:Auth:Mode=OpenIdConnect için Zest:Auth:OpenIdConnect:Authority zorunlu. " +
                        "Geliştirmede Mode=CookieStub kullanın (canlı IdP gerekmez).");
                }

                if (string.IsNullOrWhiteSpace(OpenIdConnect.ClientId))
                {
                    throw new InvalidOperationException(
                        "Zest:Auth:Mode=OpenIdConnect için Zest:Auth:OpenIdConnect:ClientId zorunlu. " +
                        "Geliştirmede Mode=CookieStub kullanın.");
                }

                return;

            case ZestAuthMode.AspNetIdentity:
                if (!AspNetIdentity.HostWiringComplete)
                {
                    throw new InvalidOperationException(
                        "Zest:Auth:Mode=AspNetIdentity iskeleti: host AddIdentity + IUserStore wiring tamamlanmadan açılamaz. " +
                        "Zest:Auth:AspNetIdentity:HostWiringComplete=true yapmadan önce Identity store'u kaydedin. " +
                        "Varsayılan Mode=CookieStub kalır; Staff≠Audience full product OUT.");
                }

                return;

            default:
                throw new InvalidOperationException($"Bilinmeyen Zest:Auth:Mode değeri: {Mode}.");
        }
    }
}
