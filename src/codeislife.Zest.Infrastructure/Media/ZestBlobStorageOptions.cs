namespace codeislife.Zest.Infrastructure.Media;

/// <summary>Disk blob kök dizini — S3 yok; yapılandırılabilir yerel path.</summary>
public sealed class ZestBlobStorageOptions
{
    public const string SectionName = "Zest:BlobStorage";

    /// <summary>Blob kök dizini (göreli veya mutlak). Varsayılan: <c>zest-blobs</c>.</summary>
    public string RootPath { get; set; } = "zest-blobs";
}
