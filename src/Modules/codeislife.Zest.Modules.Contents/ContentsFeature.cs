using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Contents;

/// <summary>Contents Feature — sayfa/canvas içerik (CRUD sonraki faz).</summary>
public sealed class ContentsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        // Canvas/ContentType registry sonraki faz.
    }
}
