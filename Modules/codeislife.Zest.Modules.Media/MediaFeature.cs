using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Media;

/// <summary>Media Feature stub — medya kütüphanesi (sonraki faz).</summary>
public sealed class MediaFeature : IZestFeature
{
    public ZestModuleManifest Manifest { get; } = new()
    {
        Id = "Zest.Media",
        Name = "Media",
        Version = "0.1.0",
        RequiresZest = ">=0.1.0",
        Description = "Medya kütüphanesi / blob (MVP stub)"
    };

    public void ConfigureServices(IServiceCollection services)
    {
        // IBlobStorage host Infrastructure stub'ından gelir.
    }
}
