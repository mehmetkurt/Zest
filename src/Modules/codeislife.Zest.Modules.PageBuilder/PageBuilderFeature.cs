using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Legacy PageBuilder Feature — menü boş; hub <c>/admin/page-builder</c> → Studio.
/// Birincil designer: <c>Zest.Studio</c> + <c>@codeislife/zest-canvas</c>; kalıcılık Contents (Save ≠ Publish).
/// </summary>
public sealed class PageBuilderFeature : ZestFeatureBase, IPageBuilderFeatureMarker
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IPageBuilderFeatureMarker>(this);
        services.AddZestAdminHelpContributor<PageBuilderHelpContributor>();
    }
}
