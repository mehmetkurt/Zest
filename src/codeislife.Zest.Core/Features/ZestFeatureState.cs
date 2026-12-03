namespace codeislife.Zest.Core.Features;

/// <summary>
/// Feature yaşam döngüsü durumu (host tarafından izlenir).
/// </summary>
public enum ZestFeatureState
{
    Discovered = 0,
    Installed = 1,
    Activated = 2,
    Deactivated = 3
}
