namespace codeislife.Zest.Core.Api;

/// <summary>
/// Content API ≠ Admin API — ayrı önekler; aynı controller/group’ta karıştırılmaz.
/// </summary>
public static class ZestApiSurfaces
{
    /// <summary>Kimlikli yönetim, draft, publish — Admin host.</summary>
    public const string AdminPrefix = "/admin/api";

    /// <summary>Yayınlanmış içerik okuma (+ public form submit) — Public host.</summary>
    public const string ContentPrefix = "/api";

    public static bool IsAdminPath(string path) =>
        path.StartsWith(AdminPrefix, StringComparison.OrdinalIgnoreCase);

    public static bool IsContentPath(string path) =>
        path.StartsWith(ContentPrefix + "/", StringComparison.OrdinalIgnoreCase)
        && !IsAdminPath(path);
}
