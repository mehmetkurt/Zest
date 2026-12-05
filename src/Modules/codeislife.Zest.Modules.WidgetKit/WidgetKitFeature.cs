using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Widget.Callout;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.WidgetKit;

/// <summary>
/// WidgetModule örneği — Callout strategy’yi Feature üzerinden kaydeder
/// (host ayrıca assembly scan yapıyorsa TryAdd ile çift kayıt yok).
/// </summary>
public sealed class WidgetKitFeature : ZestWidgetModuleBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IZestWidgetModule>(this);
        // Ayrı Widgets/Callout paketi coexist — host zaten scan ediyorsa no-op.
        services.AddZestWidgetStrategy<CalloutWidgetStrategy>();
    }
}
