namespace codeislife.Zest.Core.Auth;

/// <summary>ASP.NET Authorization policy adları (Admin host).</summary>
public static class ZestAuthPolicies
{
    /// <summary><see cref="ZestPermissions.Edit"/> claim zorunlu.</summary>
    public const string CanEdit = "ZestCanEdit";

    /// <summary><see cref="ZestPermissions.Publish"/> claim zorunlu.</summary>
    public const string CanPublish = "ZestCanPublish";

    /// <summary><see cref="ZestPermissions.Media"/> claim zorunlu.</summary>
    public const string CanManageMedia = "ZestCanManageMedia";

    /// <summary><see cref="ZestPermissions.Forms"/> claim zorunlu.</summary>
    public const string CanManageForms = "ZestCanManageForms";

    /// <summary><see cref="ZestPermissions.ContentTypes"/> claim zorunlu.</summary>
    public const string CanManageContentTypes = "ZestCanManageContentTypes";

    /// <summary><see cref="ZestPermissions.Panes"/> claim zorunlu.</summary>
    public const string CanManagePanes = "ZestCanManagePanes";

    /// <summary><see cref="ZestPermissions.Updates"/> claim zorunlu.</summary>
    public const string CanRunUpdates = "ZestCanRunUpdates";

    /// <summary><see cref="ZestPermissions.Settings"/> claim zorunlu.</summary>
    public const string CanManageSettings = "ZestCanManageSettings";

    /// <summary><see cref="ZestPermissions.Users"/> claim zorunlu.</summary>
    public const string CanManageUsers = "ZestCanManageUsers";
}
