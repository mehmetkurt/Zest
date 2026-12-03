namespace codeislife.Zest.Core.Media;

/// <summary>Medya varlık DTO — Admin API / picker yüzeyi.</summary>
public sealed class MediaAssetDocument
{
    public required Guid Id { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required long SizeBytes { get; init; }
    public required string BlobPath { get; init; }
    public string? Title { get; init; }
    public string? AltText { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required DateTimeOffset UpdatedAtUtc { get; init; }

    /// <summary>Üretilmiş görsel varyantlar (thumb/medium); görsel değilse boş.</summary>
    public IReadOnlyList<MediaVariantDocument> Variants { get; init; } = [];

    /// <summary>Admin içerik URL’i (orijinal blob stream endpoint).</summary>
    public string ContentUrl => $"/admin/api/media/{Id}/content";

    /// <summary>Grid/picker için thumb URL; yoksa orijinal.</summary>
    public string ThumbUrl
    {
        get
        {
            var thumb = Variants.FirstOrDefault(v =>
                string.Equals(v.Name, MediaVariants.Thumb, StringComparison.OrdinalIgnoreCase));
            return thumb?.ContentUrl ?? ContentUrl;
        }
    }

    /// <summary>
    /// Hero / detay / galeri kartı için medium WebP URL; yoksa thumb, sonra orijinal.
    /// LCP: hero <c>fetchpriority=high</c> + medium; galeri grid: thumb.
    /// </summary>
    public string MediumUrl
    {
        get
        {
            var medium = Variants.FirstOrDefault(v =>
                string.Equals(v.Name, MediaVariants.Medium, StringComparison.OrdinalIgnoreCase));
            return medium?.ContentUrl ?? ThumbUrl;
        }
    }

    /// <summary>Görsel ve boş alt — Admin uyarı bayrağı.</summary>
    public bool AltMissing => MediaAltRules.IsAltMissing(ContentType, AltText);
}
