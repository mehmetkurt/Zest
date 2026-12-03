namespace codeislife.Zest.Core.Media;

/// <summary>Medya blob path yardımcıları — original + varyant.</summary>
public static class MediaBlobPaths
{
    public static string VariantPath(Guid assetId, string variant, string fileExtension)
    {
        var name = MediaVariants.Normalize(variant);
        var ext = fileExtension.StartsWith('.', StringComparison.Ordinal)
            ? fileExtension
            : "." + fileExtension.TrimStart('.');
        return $"media/{assetId:N}/v/{name}{ext.ToLowerInvariant()}";
    }

    /// <summary>Bilinen teslimat (WebP) varyant path’leri (thumb/medium).</summary>
    public static IEnumerable<string> KnownDeliveryVariantPaths(Guid assetId)
    {
        foreach (var spec in MediaVariants.DefaultImageSpecs)
            yield return VariantPath(assetId, spec.Name, MediaVariants.DeliveryExtension);
    }

    /// <summary>
    /// Silme/force-regenerate temizliği — WebP + eski JPEG path’leri.
    /// </summary>
    public static IEnumerable<string> KnownCleanupVariantPaths(Guid assetId)
    {
        foreach (var spec in MediaVariants.DefaultImageSpecs)
        {
            yield return VariantPath(assetId, spec.Name, MediaVariants.DeliveryExtension);
            yield return VariantPath(assetId, spec.Name, MediaVariants.LegacyJpegExtension);
        }
    }
}
