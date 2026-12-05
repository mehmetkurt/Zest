namespace codeislife.Zest.Core.Features;

/// <summary>
/// Widget Feature tabanı — ConfigureServices içinde strategy kaydı beklenir
/// (<c>AddZestWidgetStrategy&lt;T&gt;</c> / assembly scan).
/// </summary>
public abstract class ZestWidgetModuleBase : ZestFeatureBase, IZestWidgetModule;
