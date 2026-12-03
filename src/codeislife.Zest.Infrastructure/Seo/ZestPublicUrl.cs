using Microsoft.AspNetCore.Http;

namespace codeislife.Zest.Infrastructure.Seo;

/// <summary>Public host mutlak URL yardımcıları.</summary>
public static class ZestPublicUrl
{
    public static string GetPublicBaseUrl(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var host = request.Host.Value;
        if (string.IsNullOrWhiteSpace(host))
            host = "localhost";
        return $"{request.Scheme}://{host.TrimEnd('/')}";
    }

    public static string Combine(string publicBaseUrl, string path)
    {
        var bas = (publicBaseUrl ?? string.Empty).TrimEnd('/');
        if (string.IsNullOrWhiteSpace(path) || path == "/")
            return string.IsNullOrWhiteSpace(bas) ? "/" : bas + "/";

        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return path;

        if (!path.StartsWith('/'))
            path = "/" + path;

        return string.IsNullOrWhiteSpace(bas) ? path : bas + path;
    }

    public static string ToAbsolute(string publicBaseUrl, string? urlOrPath)
    {
        if (string.IsNullOrWhiteSpace(urlOrPath))
            return string.Empty;

        var trimmed = urlOrPath.Trim();
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("//", StringComparison.Ordinal))
            return trimmed;

        return Combine(publicBaseUrl, trimmed);
    }
}
