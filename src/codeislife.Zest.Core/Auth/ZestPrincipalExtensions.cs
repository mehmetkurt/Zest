using System.Security.Claims;

namespace codeislife.Zest.Core.Auth;

/// <summary>Claim tabanlı yetki yardımcıları.</summary>
public static class ZestPrincipalExtensions
{
    public static bool HasZestPermission(this ClaimsPrincipal? user, string permission)
    {
        if (user is null || string.IsNullOrWhiteSpace(permission))
            return false;

        return user.HasClaim(ZestClaimTypes.Permission, permission);
    }

    public static bool CanEdit(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Edit);

    public static bool CanPublish(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Publish);

    public static string? GetZestDisplayName(this ClaimsPrincipal? user) =>
        user?.FindFirst(ZestClaimTypes.DisplayName)?.Value
        ?? user?.Identity?.Name;
}
