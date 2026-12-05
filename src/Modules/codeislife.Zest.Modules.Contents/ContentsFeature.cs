using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Contents;

/// <summary>
/// Contents Feature — DynamicPage Row/Cell/Widget çekirdeği + draft≠live.
/// Host <c>AddZestPersistence</c> ile EF repo kaydettiyse in-memory fallback eklenmez.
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
    }
}
