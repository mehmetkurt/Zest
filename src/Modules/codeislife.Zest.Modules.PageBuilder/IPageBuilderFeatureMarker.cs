namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Host/Admin’in PageBuilder Feature’ın DI’da kayıtlı olduğunu görmesi için ince marker.
/// Canvas mount’u değiştirmez; opsiyonel enable teşhisi.
/// </summary>
public interface IPageBuilderFeatureMarker
{
    /// <summary>Feature lifecycle aktif mi (<see cref="Core.Features.ZestFeatureBase.IsActive"/>).</summary>
    bool IsActive { get; }
}
