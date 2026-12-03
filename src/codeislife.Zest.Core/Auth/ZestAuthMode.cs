namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Admin kimlik sağlayıcı modu.
/// Varsayılan <see cref="CookieStub"/>; prod IdP / Identity yapılandırılabilir iskelet.
/// </summary>
public enum ZestAuthMode
{
    /// <summary>Geliştirme cookie stub (<c>StubZestAdminUserStore</c>). Canlı IdP gerekmez.</summary>
    CookieStub = 0,

    /// <summary>OpenID Connect (Authority + ClientId). Canlı kimlik bilgisi yalnız bu mod seçilince gerekir.</summary>
    OpenIdConnect = 1,

    /// <summary>
    /// ASP.NET Identity iskeleti — options bağlanır; gerçek <c>AddIdentity</c> + store host tamamlar.
    /// Staff≠Audience full product OUT.
    /// </summary>
    AspNetIdentity = 2
}
