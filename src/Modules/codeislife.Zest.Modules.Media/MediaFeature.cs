using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Media;

/// <summary>Media Feature — medya kütüphanesi (pipeline sonraki faz).</summary>
public sealed class MediaFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        // IBlobStorage host Infrastructure stub’ından gelir.
    }
}
