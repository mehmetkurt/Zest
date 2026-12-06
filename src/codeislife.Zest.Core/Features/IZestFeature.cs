using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Modüler Feature host sözleşmesi
/// (Install → Activate ⇄ Deactivate → Drain/Retire host state → Uninstall).
/// Process Blue-Green birincil; in-process hot-swap OUT.
/// </summary>
public interface IZestFeature
{
    ZestModuleManifest Manifest { get; }

    /// <summary>Feature’ın DI kayıtlarını host’a uygular (Activate öncesi, build zamanı).</summary>
    void ConfigureServices(IServiceCollection services);

    Task InstallAsync(CancellationToken cancellationToken = default);

    Task ActivateAsync(CancellationToken cancellationToken = default);

    Task DeactivateAsync(CancellationToken cancellationToken = default);

    Task UninstallAsync(CancellationToken cancellationToken = default);
}
