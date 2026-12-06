namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Catalog satırı — kaynak manifest + çözülmüş URL.
/// </summary>
public sealed class ZestCatalogAsset
{
    public required ZestAssetDocument Asset { get; init; }

    /// <summary><c>module</c> · <c>widget</c> · <c>theme</c>.</summary>
    public required string SourceKind { get; init; }

    public required string SourceId { get; init; }

    public required string AssemblyName { get; init; }

    public required string ManifestVersion { get; init; }

    /// <summary>Inject / serve için mutlak veya SWA URL.</summary>
    public required string Url { get; init; }
}
