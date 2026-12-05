namespace codeislife.Zest.Core.Features;

/// <summary>
/// Payment Feature tabanı — <see cref="ProviderId"/> zorunlu; Install/Activate stub-friendly.
/// </summary>
public abstract class ZestPaymentModuleBase : ZestFeatureBase, IZestPaymentModule
{
    public abstract string ProviderId { get; }

    public virtual string DisplayName => Manifest.Name;

    public virtual IReadOnlyList<string> Capabilities { get; } = [];
}
