using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Contents;

/// <summary>Contents Feature stub — sayfa/canvas içerik (sonraki faz).</summary>
public sealed class ContentsFeature : IZestFeature
{
    public ZestModuleManifest Manifest { get; } = new()
    {
        Id = "Zest.Contents",
        Name = "Contents",
        Version = "0.1.0",
        RequiresZest = ">=0.1.0",
        Description = "İçerik / sayfa / canvas şema (MVP stub)"
    };

    public void ConfigureServices(IServiceCollection services)
    {
        // Canvas/ContentType registry sonraki faz.
    }
}
