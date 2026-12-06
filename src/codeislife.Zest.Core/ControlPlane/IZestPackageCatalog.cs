namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Unified Package Catalog — keşfedilen module + widget (+ theme read-only) tek sorgulama yüzeyi.
/// Yazma / lifecycle yok; registry’ler arkada kalır.
/// </summary>
public interface IZestPackageCatalog
{
    /// <summary>Tüm keşfedilen paketler (kind sırası: module → widget → theme; id ordinal-ignore).</summary>
    IReadOnlyList<ZestPackageDescriptor> Packages { get; }

    ZestPackageDescriptor? Get(string id);

    IReadOnlyList<ZestPackageDescriptor> GetByKind(ZestPackageKind kind);
}
