namespace codeislife.Zest.Core.Media;

/// <summary>
/// Medya alt-metin disiplini — soft uyarı + opsiyonel hard gate (<c>Zest:Media:RequireAlt</c>).
/// Mevcut varlıklar soft kalır; S3 yok.
/// </summary>
public static class MediaAltRules
{
    public const string MissingAltWarningCode = "alt-text-recommended";

    public const string MissingAltRequiredCode = "alt-text-required";

    public const string MissingAltWarningMessage =
        "Görsel için alt metin önerilir (SEO/a11y). Operatör kuralı — yükleme engellenmez.";

    public const string MissingAltRequiredMessage =
        "Görsel için alt metin zorunlu (Zest:Media:RequireAlt). Yükleme reddedildi.";

    public static bool IsImageContentType(string? contentType) =>
        !string.IsNullOrWhiteSpace(contentType)
        && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

    public static bool IsAltMissing(string? contentType, string? altText) =>
        IsImageContentType(contentType) && string.IsNullOrWhiteSpace(altText);

    /// <summary>Yükleme/list yanıtına eklenecek soft uyarı kodları (RequireAlt kapalıyken).</summary>
    public static IReadOnlyList<string> CollectUploadWarnings(string? contentType, string? altText)
    {
        if (!IsAltMissing(contentType, altText))
            return Array.Empty<string>();
        return [MissingAltWarningCode];
    }

    /// <summary>
    /// Hard gate — <paramref name="requireAlt"/> true ve görsel alt eksikse <see cref="MediaAltRequiredException"/>.
    /// </summary>
    public static void EnsureAltOrThrow(string? contentType, string? altText, bool requireAlt)
    {
        if (!requireAlt)
            return;

        if (IsAltMissing(contentType, altText))
            throw new MediaAltRequiredException();
    }
}
