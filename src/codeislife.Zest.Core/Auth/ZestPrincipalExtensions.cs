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

    public static bool CanManageMedia(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Media);

    public static bool CanManageForms(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Forms);

    public static bool CanManageContentTypes(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.ContentTypes);

    public static bool CanManagePanes(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Panes);

    public static bool CanRunUpdates(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Updates);

    public static bool CanManageSettings(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Settings);

    public static bool CanManageUsers(this ClaimsPrincipal? user) =>
        user.HasZestPermission(ZestPermissions.Users);

    public static IReadOnlyList<string> GetZestPermissions(this ClaimsPrincipal? user)
    {
        if (user is null)
            return [];

        return user.FindAll(ZestClaimTypes.Permission)
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(v => v, StringComparer.Ordinal)
            .ToArray();
    }

    public static string? GetZestDisplayName(this ClaimsPrincipal? user) =>
        user?.FindFirst(ZestClaimTypes.DisplayName)?.Value
        ?? user?.Identity?.Name;
}
