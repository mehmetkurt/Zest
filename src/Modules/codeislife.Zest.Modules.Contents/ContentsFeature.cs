using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Services;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Contents;

/// <summary>
/// Contents Feature — DynamicPage Row/Cell/Widget çekirdeği + draft≠live (canvas UI sonraki faz).
/// </summary>
public sealed class ContentsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IDynamicPageRepository, InMemoryDynamicPageRepository>();
        services.AddSingleton<IPageDraftEditor, PageDraftEditor>();
        services.AddSingleton<IPagePublisher, PagePublisher>();
    }
}
