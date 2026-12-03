using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms.Persistence;
using codeislife.Zest.Modules.Forms.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Modules.Forms;

/// <summary>Forms Feature — tanım + gönderim runtime; Admin builder UI (alan ekle/çıkar/kaydet).</summary>
public sealed class FormsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.TryAddSingleton<IFormDefinitionRepository, InMemoryFormDefinitionRepository>();
        services.TryAddSingleton<IFormSubmissionRepository, InMemoryFormSubmissionRepository>();
        services.AddSingleton<IFormRuntime, FormRuntime>();
    }
}
