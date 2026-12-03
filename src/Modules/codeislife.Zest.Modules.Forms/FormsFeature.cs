using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Forms;

/// <summary>Forms Feature — form tanımları (runtime sonraki faz).</summary>
public sealed class FormsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
    }
}
