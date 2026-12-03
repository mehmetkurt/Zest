using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Modules.Media.Persistence;
using codeislife.Zest.Modules.Media.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Media;

/// <summary>Media Feature — kütüphane + blob; transform/pipeline sonraki faz.</summary>
public sealed class MediaFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.TryAddSingleton<IMediaAssetRepository, InMemoryMediaAssetRepository>();
        services.AddSingleton<IMediaLibrary, MediaLibrary>();
        // IBlobStorage host Infrastructure’dan (InMemoryBlobStorage) gelir.
    }
}
