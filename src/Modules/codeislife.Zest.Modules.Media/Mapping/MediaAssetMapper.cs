using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;

namespace codeislife.Zest.Modules.Media.Mapping;

internal static class MediaAssetMapper
{
    public static MediaAssetDocument ToDocument(
        MediaAsset asset,
        IReadOnlyList<MediaVariantDocument>? variants = null) => new()
    {
        Id = asset.Id,
        FileName = asset.FileName,
        ContentType = asset.ContentType,
        SizeBytes = asset.SizeBytes,
        BlobPath = asset.BlobPath,
        Title = asset.Title,
        AltText = asset.AltText,
        CreatedAtUtc = asset.CreatedAtUtc,
        UpdatedAtUtc = asset.UpdatedAtUtc,
        Variants = variants ?? []
    };
}
