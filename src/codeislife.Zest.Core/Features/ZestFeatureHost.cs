using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Kayıtlı Feature örneklerini tutar; bağımlılık sırası, DI ve yaşam döngüsünü yönetir.
/// </summary>
public sealed class ZestFeatureHost : IZestFeatureRegistry
{
    private readonly List<IZestFeature> _features = [];
    private readonly Dictionary<string, ZestFeatureState> _states = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyList<IZestFeature>? _ordered;
    private bool _servicesConfigured;

    public IReadOnlyList<IZestFeature> Features => _ordered ?? OrderFeatures();

    public ZestFeatureHost AddFeature(IZestFeature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        EnsureNotConfigured();

        if (_features.Any(f => string.Equals(f.Manifest.Id, feature.Manifest.Id, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Feature already registered: {feature.Manifest.Id}");
        }

        _features.Add(feature);
        _states[feature.Manifest.Id] = ZestFeatureState.Discovered;
        _ordered = null;
        return this;
    }

    public ZestFeatureHost AddFeature<TFeature>()
        where TFeature : class, IZestFeature, new()
        => AddFeature(new TFeature());

    public ZestFeatureHost AddFeaturesFromAssemblies(params System.Reflection.Assembly[] assemblies)
    {
        foreach (var feature in ZestFeatureDiscovery.CreateFeatures(assemblies))
        {
            AddFeature(feature);
        }

        return this;
    }

    public IZestFeature? GetFeature(string featureId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(featureId);
        return Features.FirstOrDefault(f =>
            string.Equals(f.Manifest.Id, featureId, StringComparison.OrdinalIgnoreCase));
    }

    public ZestFeatureState GetState(string featureId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(featureId);
        if (!_states.TryGetValue(featureId, out var state))
        {
            throw new KeyNotFoundException($"Feature not registered: {featureId}");
        }

        return state;
    }

    public bool IsActivated(string featureId)
        => GetState(featureId) == ZestFeatureState.Activated;

    /// <summary>Activated veya Draining — process hâlâ paketi taşıyor.</summary>
    public bool IsLive(string featureId)
    {
        var state = GetState(featureId);
        return state is ZestFeatureState.Activated or ZestFeatureState.Draining;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        EnsureNotConfigured();

        var ordered = OrderFeatures();
        ValidateDependencies(ordered);

        foreach (var feature in ordered)
        {
            feature.ConfigureServices(services);
        }

        services.AddSingleton<IZestFeatureRegistry>(this);
        services.AddSingleton(this);
        services.AddHostedService<ZestFeatureLifecycleHostedService>();
        _servicesConfigured = true;
    }

    public async Task InstallAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var feature in Features)
        {
            if (_states[feature.Manifest.Id] is not ZestFeatureState.Discovered)
            {
                continue;
            }

            await feature.InstallAsync(cancellationToken).ConfigureAwait(false);
            _states[feature.Manifest.Id] = ZestFeatureState.Installed;
        }
    }

    public async Task ActivateAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var feature in Features)
        {
            var state = _states[feature.Manifest.Id];
            if (state is ZestFeatureState.Activated)
            {
                continue;
            }

            if (state is ZestFeatureState.Discovered)
            {
                await feature.InstallAsync(cancellationToken).ConfigureAwait(false);
                _states[feature.Manifest.Id] = ZestFeatureState.Installed;
            }

            await feature.ActivateAsync(cancellationToken).ConfigureAwait(false);
            _states[feature.Manifest.Id] = ZestFeatureState.Activated;
        }
    }

    /// <summary>
    /// Activated → Draining (zero-downtime drain). Zaten draining olanlar atlanır.
    /// </summary>
    public Task BeginDrainAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        foreach (var feature in Features)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_states[feature.Manifest.Id] is not ZestFeatureState.Activated)
                continue;

            _states[feature.Manifest.Id] = ZestFeatureState.Draining;
        }

        return Task.CompletedTask;
    }

    public async Task DeactivateAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var feature in Features.Reverse())
        {
            var state = _states[feature.Manifest.Id];
            if (state is not (ZestFeatureState.Activated or ZestFeatureState.Draining))
            {
                continue;
            }

            await feature.DeactivateAsync(cancellationToken).ConfigureAwait(false);
            _states[feature.Manifest.Id] = ZestFeatureState.Deactivated;
        }
    }

    /// <summary>Deactivated (veya Draining) → Retired.</summary>
    public Task RetireAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        foreach (var feature in Features.Reverse())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var state = _states[feature.Manifest.Id];
            if (state is not (ZestFeatureState.Deactivated or ZestFeatureState.Draining))
                continue;

            _states[feature.Manifest.Id] = ZestFeatureState.Retired;
        }

        return Task.CompletedTask;
    }

    internal IReadOnlyList<IZestFeature> OrderFeatures()
    {
        if (_ordered is not null)
        {
            return _ordered;
        }

        _ordered = TopologicalSort(_features);
        return _ordered;
    }

    private void EnsureNotConfigured()
    {
        if (_servicesConfigured)
        {
            throw new InvalidOperationException("ZestFeatureHost already configured; cannot add more features.");
        }
    }

    private static void ValidateDependencies(IReadOnlyList<IZestFeature> ordered)
    {
        var ids = ordered.Select(f => f.Manifest.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var feature in ordered)
        {
            foreach (var dep in feature.Manifest.Dependencies)
            {
                if (!ids.Contains(dep))
                {
                    throw new InvalidOperationException(
                        $"Feature '{feature.Manifest.Id}' depends on missing feature '{dep}'.");
                }
            }
        }
    }

    private static IReadOnlyList<IZestFeature> TopologicalSort(IReadOnlyList<IZestFeature> features)
    {
        var byId = features.ToDictionary(f => f.Manifest.Id, StringComparer.OrdinalIgnoreCase);
        var visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<IZestFeature>(features.Count);

        void Visit(string id)
        {
            if (visited.Contains(id))
            {
                return;
            }

            if (!visiting.Add(id))
            {
                throw new InvalidOperationException($"Circular feature dependency involving '{id}'.");
            }

            if (!byId.TryGetValue(id, out var feature))
            {
                visiting.Remove(id);
                return;
            }

            foreach (var dep in feature.Manifest.Dependencies)
            {
                Visit(dep);
            }

            visiting.Remove(id);
            visited.Add(id);
            result.Add(feature);
        }

        foreach (var feature in features.OrderBy(f => f.Manifest.Id, StringComparer.OrdinalIgnoreCase))
        {
            Visit(feature.Manifest.Id);
        }

        return result;
    }
}

/// <summary>
/// Host start/stop’ta Feature Install → Activate / Deactivate yaşam döngüsünü çalıştırır.
/// </summary>
public sealed class ZestFeatureLifecycleHostedService : IHostedService
{
    private readonly ZestFeatureHost _host;
    private readonly ILogger<ZestFeatureLifecycleHostedService> _logger;

    public ZestFeatureLifecycleHostedService(
        ZestFeatureHost host,
        ILogger<ZestFeatureLifecycleHostedService> logger)
    {
        _host = host;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Zest Feature lifecycle: Install + Activate ({Count} feature)", _host.Features.Count);
        await _host.InstallAllAsync(cancellationToken).ConfigureAwait(false);
        await _host.ActivateAllAsync(cancellationToken).ConfigureAwait(false);

        foreach (var feature in _host.Features)
        {
            _logger.LogInformation(
                "Feature {FeatureId} v{Version} → {State}",
                feature.Manifest.Id,
                feature.Manifest.Version,
                _host.GetState(feature.Manifest.Id));
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Zest Feature lifecycle: Drain → Deactivate → Retire");
        await _host.BeginDrainAllAsync(cancellationToken).ConfigureAwait(false);
        await _host.DeactivateAllAsync(cancellationToken).ConfigureAwait(false);
        await _host.RetireAllAsync(cancellationToken).ConfigureAwait(false);
    }
}
