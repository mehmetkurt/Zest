using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Authentication;

namespace codeislife.Zest.Web.Admin.Auth;

/// <summary>
/// OIDC / Identity oturumlarında dış claim → <c>zest_permission</c> zenginleştirmesi.
/// Cookie stub zaten permission taşır; transformation idempotent kalır.
/// </summary>
public sealed class ZestPermissionClaimsTransformation(IZestPermissionClaimMapper mapper)
    : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);
        return Task.FromResult(mapper.EnrichWithPermissions(principal));
    }
}
