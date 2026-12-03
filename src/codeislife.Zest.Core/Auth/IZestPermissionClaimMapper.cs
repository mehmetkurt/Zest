using System.Security.Claims;

namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Dış IdP / Identity claim'lerini Zest capability (<see cref="ZestClaimTypes.Permission"/>) claim'lerine çevirir.
/// Cookie stub kullanıcıları zaten permission taşır; OIDC/Identity için <c>Zest:Auth:ClaimMappings</c> kullanılır.
/// </summary>
public interface IZestPermissionClaimMapper
{
    /// <summary>Kaynak principal'dan zest.* permission string'lerini üretir (tekrarsız).</summary>
    IReadOnlyList<string> MapPermissions(ClaimsPrincipal principal);

    /// <summary>
    /// Principal'a eksik <see cref="ZestClaimTypes.Permission"/> claim'lerini ekler.
    /// Zaten permission taşıyan kimliklerde no-op (cookie stub).
    /// </summary>
    ClaimsPrincipal EnrichWithPermissions(ClaimsPrincipal principal);
}
