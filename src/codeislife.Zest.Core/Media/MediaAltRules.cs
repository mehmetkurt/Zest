namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya prod alt-metin disiplini — soft uyarı iskeleti (hard reject yok).
/// Görsellerde alt önerilir; SEO/a11y operatör kuralı.
/// </summary>
public static class MediaAltRules
{
    public const string MissingAltWarningCode = "alt-text-recommended";

    public const string MissingAltWarningMessage =
        "Görsel için alt metin önerilir (SEO/a11y). Operatör kuralı — yükleme engellenmez.";

    public static bool IsImageContentType(string? contentType) =>
        !string.IsNullOrWhiteSpace(contentType)
        && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

    public static bool IsAltMissing(string? contentType, string? altText) =>
        IsImageContentType(contentType) && string.IsNullOrWhiteSpace(altText);

    /// <summary>Yükleme/list yanıtına eklenecek soft uyarı kodları.</summary>
    public static IReadOnlyList<string> CollectUploadWarnings(string? contentType, string? altText)
    {
        if (!IsAltMissing(contentType, altText))
            return Array.Empty<string>();
        return [MissingAltWarningCode];
    }
}
