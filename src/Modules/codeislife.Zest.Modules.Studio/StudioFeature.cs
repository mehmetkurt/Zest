using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Studio;

/// <summary>
/// Opsiyonel Page Studio Feature (<c>Zest.Studio</c>) — CMS sayfa/layout; descriptor + Admin menü; kalıcılık Contents.
/// </summary>
public sealed class StudioFeature : ZestFeatureBase, IZestStudioFeatureMarker
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IZestStudioFeatureMarker>(this);
        services.AddSingleton<IStudioPlacementValidator, StudioDropPolicy>();
        services.AddSingleton<IZestStudioDocumentComposer, ZestStudioDocumentComposer>();
        services.AddZestAdminHelpContributor<StudioHelpContributor>();
    }
}
