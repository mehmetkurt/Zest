using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Forms;

/// <summary>Forms Feature stub — form tanımları (sonraki faz).</summary>
public sealed class FormsFeature : IZestFeature
{
    public ZestModuleManifest Manifest { get; } = new()
    {
        Id = "Zest.Forms",
        Name = "Forms",
        Version = "0.1.0",
        RequiresZest = ">=0.1.0",
        Description = "Formlar (MVP stub)"
    };

    public void ConfigureServices(IServiceCollection services)
    {
    }
}
