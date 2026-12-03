using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Kayıtlı Feature örneklerini tutar ve DI yapılandırmasını uygular.
/// </summary>
public sealed class ZestFeatureHost
{
    private readonly List<IZestFeature> _features = [];

    public IReadOnlyList<IZestFeature> Features => _features;

    public ZestFeatureHost AddFeature(IZestFeature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        if (_features.Any(f => f.Manifest.Id == feature.Manifest.Id))
        {
            throw new InvalidOperationException($"Feature already registered: {feature.Manifest.Id}");
        }

        _features.Add(feature);
        return this;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        foreach (var feature in _features)
        {
            feature.ConfigureServices(services);
        }

        services.AddSingleton(this);
    }
}
