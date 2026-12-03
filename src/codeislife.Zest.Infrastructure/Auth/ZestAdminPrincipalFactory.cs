using System.Security.Claims;
using codeislife.Zest.Core.Auth;

namespace codeislife.Zest.Infrastructure.Auth;

/// <summary>Stub kullanıcıdan <see cref="ClaimsPrincipal"/> üretir (cookie / test).</summary>
public static class ZestAdminPrincipalFactory
{
    public const string DefaultAuthenticationType = "ZestAdmin";

    public static ClaimsPrincipal Create(ZestAdminUser user, string? authenticationType = null)
    {
        ArgumentNullException.ThrowIfNull(user);

        var authType = string.IsNullOrWhiteSpace(authenticationType)
            ? DefaultAuthenticationType
            : authenticationType;

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.NameIdentifier, user.UserName),
            new(ZestClaimTypes.DisplayName, user.DisplayName)
        };

        foreach (var permission in user.Permissions.Distinct(StringComparer.Ordinal))
            claims.Add(new Claim(ZestClaimTypes.Permission, permission));

        var identity = new ClaimsIdentity(claims, authType, ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }
}
