using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms.Persistence;
using codeislife.Zest.Modules.Forms.Services;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Forms;

/// <summary>Forms Feature — tanım + gönderim runtime; advanced builder UI sonraki faz.</summary>
public sealed class FormsFeature : ZestFeatureBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IFormDefinitionRepository, InMemoryFormDefinitionRepository>();
        services.AddSingleton<IFormSubmissionRepository, InMemoryFormSubmissionRepository>();
        services.AddSingleton<IFormRuntime, FormRuntime>();
    }
}
