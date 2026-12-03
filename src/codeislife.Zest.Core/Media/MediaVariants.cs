namespace codeislife.Zest.Core.Media;

/// <summary>Standart görsel varyant adları (thumb / medium / original) + teslimat formatı.</summary>
public static class MediaVariants
{
    public const string Original = "original";
    public const string Thumb = "thumb";
    public const string Medium = "medium";

    /// <summary>Varyant teslimat içerik tipi (ImageSharp WebP).</summary>
    public const string DeliveryContentType = "image/webp";

    /// <summary>Varyant blob uzantısı.</summary>
    public const string DeliveryExtension = ".webp";

    /// <summary>Eski JPEG varyant uzantısı (temizlik / okuma geriye uyumluluk).</summary>
    public const string LegacyJpegExtension = ".jpg";

    /// <summary>Eski JPEG içerik tipi.</summary>
    public const string LegacyJpegContentType = "image/jpeg";

    /// <summary>Yükleme sonrası üretilen varsayılan resize profilleri.</summary>
    public static IReadOnlyList<MediaVariantSpec> DefaultImageSpecs { get; } =
    [
        new(Thumb, MaxWidth: 160, MaxHeight: 160),
        new(Medium, MaxWidth: 800, MaxHeight: 800)
    ];

    public static bool IsOriginal(string? variant) =>
        string.IsNullOrWhiteSpace(variant)
        || string.Equals(variant.Trim(), Original, StringComparison.OrdinalIgnoreCase);

    public static string Normalize(string variant)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(variant);
        return variant.Trim().ToLowerInvariant();
    }
}

/// <summary>Resize hedefi — max kutu içinde oran korunur.</summary>
public sealed record MediaVariantSpec(string Name, int MaxWidth, int MaxHeight);
