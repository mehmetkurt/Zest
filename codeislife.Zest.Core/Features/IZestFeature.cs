using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Modüler Feature host sözleşmesi (Install → Activate → … yaşam döngüsü stub).
/// </summary>
public interface IZestFeature
{
    ZestModuleManifest Manifest { get; }

    void ConfigureServices(IServiceCollection services);

    Task InstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    Task ActivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    Task DeactivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    Task UninstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
