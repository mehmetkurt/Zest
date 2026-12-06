namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Admin ↔ Public çapraz host köprüsü (Website Edit).
/// Yapılandırma: <c>Zest:Hosts</c>.
/// </summary>
public sealed class ZestHostOptions
{
    public const string SectionName = "Zest:Hosts";

    /// <summary>Admin kök URL — örn. <c>http://localhost:5289</c>.</summary>
    public string AdminBaseUrl { get; set; } = "http://localhost:5289";

    /// <summary>Public/storefront kök URL — örn. <c>http://localhost:5122</c>.</summary>
    public string PublicBaseUrl { get; set; } = "http://localhost:5122";

    public string NormalizeAdminBaseUrl() => NormalizeBase(AdminBaseUrl, "http://localhost:5289");

    public string NormalizePublicBaseUrl() => NormalizeBase(PublicBaseUrl, "http://localhost:5122");

    private static string NormalizeBase(string? value, string fallback)
    {
        var raw = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim().TrimEnd('/');
        return Uri.TryCreate(raw, UriKind.Absolute, out _) ? raw : fallback.TrimEnd('/');
    }
}
