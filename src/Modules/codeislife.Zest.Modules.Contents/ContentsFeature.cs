using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.ContentTypes;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Services;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Contents;

/// <summary>
/// Contents Feature — DynamicPage Row/Cell/Widget çekirdeği + draft≠live + Admin katalog MVC + CT seed contribution.
/// Host <c>AddZestPersistence</c> ile EF repo kaydettiyse in-memory fallback eklenmez.
/// Admin MVC ApplicationPart yalnızca host <c>AddControllersWithViews</c> sonrası kaydedilir (Public atlanır).
/// </summary>
public sealed class ContentsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.TryAddSingleton<IDynamicPageRepository, InMemoryDynamicPageRepository>();
        services.AddSingleton<IPageDraftEditor, PageDraftEditor>();
        services.AddSingleton<IPagePublisher, PagePublisher>();
        services.AddZestAdminHelpContributor<ContentsHelpContributor>();
        services.AddZestContentTypeSeedContributor<ContentsContentTypeSeedContributor>();
        TryRegisterAdminMvcPart(services);
    }

    /// <summary>
    /// Katalog + tip-özel thin redirect controller/view’ları Feature assembly’den keşfet.
    /// Public host MVC kaydetmediği için no-op kalır.
    /// </summary>
    private static void TryRegisterAdminMvcPart(IServiceCollection services)
    {
        var descriptor = services.FirstOrDefault(sd => sd.ServiceType == typeof(ApplicationPartManager));
        if (descriptor?.ImplementationInstance is not ApplicationPartManager manager)
            return;

        var assembly = typeof(ContentsFeature).Assembly;
        if (manager.ApplicationParts.OfType<AssemblyPart>().Any(p => p.Assembly == assembly))
            return;

        manager.ApplicationParts.Add(new AssemblyPart(assembly));
    }
}
