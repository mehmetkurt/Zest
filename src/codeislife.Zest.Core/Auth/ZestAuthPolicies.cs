namespace codeislife.Zest.Core.Auth;

/// <summary>ASP.NET Authorization policy adları (Admin host).</summary>
public static class ZestAuthPolicies
{
    /// <summary><see cref="ZestPermissions.Edit"/> claim zorunlu.</summary>
    public const string CanEdit = "ZestCanEdit";

    /// <summary><see cref="ZestPermissions.Publish"/> claim zorunlu.</summary>
    public const string CanPublish = "ZestCanPublish";
}
