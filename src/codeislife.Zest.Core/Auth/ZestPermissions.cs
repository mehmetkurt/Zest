namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Capability string'leri — <c>edit ≠ publish</c> (Save ≠ Publish yetki ayrımı).
/// </summary>
public static class ZestPermissions
{
    /// <summary>Draft düzenleme, medya/form CRUD (yayınlama yok).</summary>
    public const string Edit = "zest.edit";

    /// <summary>Publish / Unpublish / formu yayına alma.</summary>
    public const string Publish = "zest.publish";
}
