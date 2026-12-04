namespace codeislife.Zest.Core.Installation;

/// <summary>
/// First-run gate kararı (Faz 3) — saf kural; I/O yok.
/// Interactive + not-installed → gate açık. Preconfigured / env completed / marker completed → kapalı.
/// Public host gate kullanmaz (D3).
/// </summary>
public static class ZestInstallationGateEvaluator
{
    /// <summary>
    /// Admin first-run gate aktif mi?
    /// </summary>
    public static bool IsGateActive(
        ZestInstallationMode mode,
        bool envCompleted,
        bool markerCompleted)
    {
        if (mode != ZestInstallationMode.Interactive)
            return false;

        if (envCompleted)
            return false;

        if (markerCompleted)
            return false;

        return true;
    }

    /// <summary>
    /// Gate açıkken izin verilen Admin path mi?
    /// Setup, login/logout/denied, installation API.
    /// </summary>
    public static bool IsAllowedPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        var p = path.Trim();
        if (p.Length > 1 && p.EndsWith('/'))
            p = p.TrimEnd('/');

        return p.Equals("/admin/setup", StringComparison.OrdinalIgnoreCase)
               || p.StartsWith("/admin/setup/", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/account/login", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/account/logout", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/account/denied", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/api/settings/installation", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/api/settings/installation/probe", StringComparison.OrdinalIgnoreCase)
               || p.Equals("/admin/error", StringComparison.OrdinalIgnoreCase);
    }
}
