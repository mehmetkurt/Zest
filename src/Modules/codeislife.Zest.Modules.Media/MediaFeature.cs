using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Modules.Media.Persistence;
using codeislife.Zest.Modules.Media.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Media;

/// <summary>Media Feature — kütüphane + blob + transform/varyant pipeline.</summary>
public sealed class MediaFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.TryAddSingleton<IMediaAssetRepository, InMemoryMediaAssetRepository>();
        services.TryAddSingleton<IMediaTransformPipeline, PassThroughMediaTransformPipeline>();
        services.AddSingleton<IMediaLibrary, MediaLibrary>();
        services.AddSingleton<IMediaAltInventory, MediaAltInventory>();
        services.AddZestAdminHelpContributor<MediaHelpContributor>();
        // Disk IBlobStorage + ImageSharp pipeline host Infrastructure’dan gelir.
    }
}

/// <summary>Feature-only fallback — varyant üretmez (host ImageSharp kaydı yoksa).</summary>
internal sealed class PassThroughMediaTransformPipeline : IMediaTransformPipeline
{
    public bool Supports(string contentType) => false;

    public Task<IReadOnlyList<MediaTransformResult>> GenerateAsync(
        Stream source,
        string contentType,
        IReadOnlyList<MediaVariantSpec>? specs = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MediaTransformResult>>([]);
}
