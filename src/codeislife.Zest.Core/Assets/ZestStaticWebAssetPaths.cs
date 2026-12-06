namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Static Web Assets path yardımcıları — <c>/_content/{Assembly}/…</c> surface sınırı.
/// </summary>
public static class ZestStaticWebAssetPaths
{
    /// <summary>
    /// Public host’ta engellenecek admin-only SWA path mi?
    /// Örn. <c>/_content/codeislife.Zest.Modules.Media/admin/css/x.css</c> → true.
    /// </summary>
    public static bool IsAdminSurfaceContentPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        var value = path.AsSpan().Trim();
        if (value.Length == 0)
            return false;

        // Query/fragment yok say — PathString genelde query içermez.
        if (!value.StartsWith(ZestAssetConventions.StaticWebAssetsContentPrefix, StringComparison.OrdinalIgnoreCase))
            return false;

        var rest = value[ZestAssetConventions.StaticWebAssetsContentPrefix.Length..];
        var slash = rest.IndexOf('/');
        if (slash < 0)
            return false;

        var afterAssembly = rest[(slash + 1)..];
        return afterAssembly.Equals("admin", StringComparison.OrdinalIgnoreCase)
               || afterAssembly.StartsWith("admin/", StringComparison.OrdinalIgnoreCase);
    }
}
