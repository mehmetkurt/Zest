namespace codeislife.Zest.Core.Features;

/// <summary>
/// Genel Feature tabanı — <see cref="ZestFeatureBase"/> + <see cref="IZestBaseModule"/>.
/// Manifest <c>kind</c> yoksa varsayılan base.
/// Yeni paketler: RCL + <c>wwwroot/{admin|public}</c> + <c>assets[]</c>;
/// <see cref="ZestModulePackageExtensions.AddZestBaseModulePackage"/> ile Part kaydı.
/// </summary>
public abstract class ZestBaseModule : ZestFeatureBase, IZestBaseModule;
