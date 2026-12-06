namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Conventional paket asset layout (P6) — <c>wwwroot/{admin|public}/…</c>.
/// Manifest <c>path</c> her zaman wwwroot göreli; kaynak <c>styles/</c>/<c>scripts/</c> serve edilmez.
/// </summary>
public static class ZestAssetConventions
{
    /// <summary>Admin surface wwwroot öneki.</summary>
    public const string AdminRoot = "admin";

    /// <summary>Public surface wwwroot öneki.</summary>
    public const string PublicRoot = "public";

    /// <summary>CSS alt klasörü.</summary>
    public const string CssSegment = "css";

    /// <summary>JS alt klasörü.</summary>
    public const string JsSegment = "js";

    /// <summary>Image alt klasörü.</summary>
    public const string ImgSegment = "img";

    /// <summary>Font alt klasörü.</summary>
    public const string FontSegment = "fonts";

    /// <summary>Kaynak SCSS kökü (build girdi; serve yok).</summary>
    public const string StylesSourceRoot = "styles";

    /// <summary>Kaynak TS/JS kökü (build girdi; serve yok).</summary>
    public const string ScriptsSourceRoot = "scripts";

    /// <summary>
    /// Static Web Assets URL öneki — <c>/_content/{assemblyName}/</c>.
    /// </summary>
    public const string StaticWebAssetsContentPrefix = "/_content/";

    /// <summary>
    /// Path’in conventional surface köküyle başlayıp başlamadığını kontrol eder.
    /// Mutlak URL (<c>http</c>/<c>https</c>) veya kök-mutlak (<c>/</c>) tema geçiş path’leri kabul edilir (henüz SWA değil).
    /// </summary>
    public static bool IsConventionalOrLegacyPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        if (path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith('/'))
            return true;

        return path.StartsWith(AdminRoot + "/", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith(PublicRoot + "/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Manifest <c>version</c> ile query cache-bust üretir (<c>?v={version}</c>).
    /// SWA fingerprint yokken catalog fallback.
    /// </summary>
    public static string AppendVersionQuery(string url, string? manifestVersion)
    {
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(manifestVersion))
            return url;

        var separator = url.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return $"{url}{separator}v={Uri.EscapeDataString(manifestVersion)}";
    }

    /// <summary>
    /// SWA içerik URL’si — <c>/_content/{assemblyName}/{wwwrootRelativePath}</c>.
    /// </summary>
    public static string BuildStaticWebAssetUrl(string assemblyName, string wwwrootRelativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);
        ArgumentException.ThrowIfNullOrWhiteSpace(wwwrootRelativePath);

        var relative = wwwrootRelativePath.TrimStart('/');
        return $"{StaticWebAssetsContentPrefix}{assemblyName}/{relative}";
    }
}
