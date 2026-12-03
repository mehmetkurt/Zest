using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Manifest’i assembly yanındaki <c>zest.module.json</c>’dan yükleyen Feature tabanı.
/// </summary>
public abstract class ZestFeatureBase : IZestFeature
{
    private int _activationCount;

    protected ZestFeatureBase()
    {
        Manifest = ZestModuleManifestLoader.LoadFromAssembly(GetType().Assembly);
    }

    public ZestModuleManifest Manifest { get; }

    /// <summary>Activate çağrı sayısı (host wiring / test gözlemi).</summary>
    public int ActivationCount => _activationCount;

    public bool IsActive { get; private set; }

    public abstract void ConfigureServices(IServiceCollection services);

    public virtual Task InstallAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public virtual Task ActivateAsync(CancellationToken cancellationToken = default)
    {
        IsActive = true;
        Interlocked.Increment(ref _activationCount);
        return Task.CompletedTask;
    }

    public virtual Task DeactivateAsync(CancellationToken cancellationToken = default)
    {
        IsActive = false;
        return Task.CompletedTask;
    }

    public virtual Task UninstallAsync(CancellationToken cancellationToken = default)
    {
        IsActive = false;
        return Task.CompletedTask;
    }
}
