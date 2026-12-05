namespace codeislife.Zest.Core.Features;

/// <summary>
/// Genel Feature tabanı — <see cref="ZestFeatureBase"/> + <see cref="IZestBaseModule"/>.
/// Manifest <c>kind</c> yoksa varsayılan base.
/// </summary>
public abstract class ZestBaseModule : ZestFeatureBase, IZestBaseModule;
