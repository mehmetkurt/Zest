using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.ContentTypes;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Contents;

/// <summary>
/// Contents Feature — DynamicPage Row/Cell/Widget çekirdeği + draft≠live + Admin katalog MVC + CT seed contribution.
/// Host <c>AddZestPersistence</c> ile EF repo kaydettiyse in-memory fallback eklenmez.
/// Admin MVC ApplicationPart <see cref="ZestFeatureMvcPartExtensions.AddZestFeatureMvcPart"/> ile
/// (Public host’ta no-op).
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
        services.AddZestFeatureMvcPart(typeof(ContentsFeature).Assembly);
    }
}
