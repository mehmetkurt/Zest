namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Legacy PageBuilder Feature marker — host DI keşfi; birincil yüzey Zest.Studio.
/// Canvas mount’u değiştirmez; opsiyonel enable teşhisi.
/// </summary>
public interface IPageBuilderFeatureMarker
{
    /// <summary>Feature lifecycle aktif mi (<see cref="Core.Features.ZestFeatureBase.IsActive"/>).</summary>
    bool IsActive { get; }
}
