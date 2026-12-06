namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Page Studio Close <c>returnUrl</c> güvenliği — Admin local path veya allowlisted Public host.
/// </summary>
public static class ZestStudioReturnUrls
{
    /// <summary>
    /// Local Admin path veya yapılandırılmış Public tabanına uyan absolute URL.
    /// </summary>
    public static bool IsAllowed(string? returnUrl, string? publicBaseUrl, Func<string, bool> isLocalUrl)
    {
        ArgumentNullException.ThrowIfNull(isLocalUrl);
        if (string.IsNullOrWhiteSpace(returnUrl))
            return false;

        var trimmed = returnUrl.Trim();
        if (isLocalUrl(trimmed))
            return true;

        if (string.IsNullOrWhiteSpace(publicBaseUrl))
            return false;

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var candidate))
            return false;
        if (!Uri.TryCreate(publicBaseUrl.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var pubRoot))
            return false;

        if (!string.Equals(candidate.Scheme, pubRoot.Scheme, StringComparison.OrdinalIgnoreCase))
            return false;
        if (!string.Equals(candidate.Host, pubRoot.Host, StringComparison.OrdinalIgnoreCase))
            return false;
        if (candidate.Port != pubRoot.Port)
            return false;

        // Open redirect: yalnız aynı origin; path serbest (public slug).
        return true;
    }

    /// <summary>İzinliyse returnUrl; değilse <paramref name="fallback"/>.</summary>
    public static string Resolve(
        string? returnUrl,
        string? publicBaseUrl,
        Func<string, bool> isLocalUrl,
        string fallback)
    {
        if (IsAllowed(returnUrl, publicBaseUrl, isLocalUrl))
            return returnUrl!.Trim();
        return string.IsNullOrWhiteSpace(fallback) ? "/admin/pages" : fallback;
    }

    /// <summary>Public absolute URL birleştir (slug path).</summary>
    public static string CombinePublic(string publicBaseUrl, string pathAndQuery)
    {
        var root = publicBaseUrl.Trim().TrimEnd('/');
        if (string.IsNullOrWhiteSpace(pathAndQuery))
            return root + "/";

        var pq = pathAndQuery.Trim();
        if (!pq.StartsWith('/'))
            pq = "/" + pq;
        return root + pq;
    }
}
