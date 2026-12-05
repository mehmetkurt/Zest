using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Opsiyonel PageBuilder Feature — Faz 0/1 iskelet.
/// Contents canvas mount’unu değiştirmez; sonraki fazlarda chrome / clipboard / switcher.
/// </summary>
public sealed class PageBuilderFeature : ZestFeatureBase, IPageBuilderFeatureMarker
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IPageBuilderFeatureMarker>(this);
    }
}
