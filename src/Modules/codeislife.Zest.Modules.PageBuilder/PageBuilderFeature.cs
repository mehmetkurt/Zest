using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Opsiyonel PageBuilder Feature — paket + Admin menü/studio hub.
/// Designer UX <c>@codeislife/zest-canvas</c> içinde; kalıcılık Contents (Save ≠ Publish).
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
