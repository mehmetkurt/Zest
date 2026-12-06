using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.ControlPlane;

/// <inheritdoc cref="IZestPackageControlPlane" />
public sealed class ZestPackageControlPlane(IServiceProvider services) : IZestPackageControlPlane
{
    public IReadOnlyList<ZestPackageDescriptor> Packages => BuildCatalog();

    public ZestPackageDescriptor? Get(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Packages.FirstOrDefault(p =>
            string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<ZestPackageDescriptor> GetByKind(ZestPackageKind kind)
        => Packages.Where(p => p.Kind == kind).ToArray();

    public bool IsActive(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        var descriptor = Get(id);
        if (descriptor is null)
            return false;

        return descriptor.Kind switch
        {
            ZestPackageKind.Module =>
                services.GetService<IZestFeatureRegistry>()?.IsLive(id) == true,
            ZestPackageKind.Widget =>
                IsWidgetEnabled(id),
            ZestPackageKind.Theme =>
                string.Equals(
                    services.GetService<IZestThemeRegistry>()?.ActiveThemeId,
                    id,
                    StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    public ZestFeatureState? GetModuleState(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        var features = services.GetService<IZestFeatureRegistry>();
        if (features is null || features.GetFeature(id) is null)
            return null;

        return features.GetState(id);
    }

    public bool IsDraining(string id) =>
        GetModuleState(id) == ZestFeatureState.Draining;

    public string? ActiveVersion(string id) => Get(id)?.Version;

    public bool IsWidgetEnabled(string widgetType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);
        var widgets = services.GetService<IWidgetStrategyRegistry>();
        if (widgets?.GetStrategy(widgetType) is null)
            return false;

        var enablement = services.GetService<IWidgetEnablementStore>();
        return enablement is null || enablement.IsEnabled(widgetType);
    }

    private IReadOnlyList<ZestPackageDescriptor> BuildCatalog()
    {
        var list = new List<ZestPackageDescriptor>();

        var features = services.GetService<IZestFeatureRegistry>();
        if (features is not null)
        {
            foreach (var feature in features.Features)
            {
                var manifest = feature.Manifest;
                list.Add(new ZestPackageDescriptor
                {
                    Id = manifest.Id,
                    Kind = ZestPackageKind.Module,
                    Version = manifest.Version,
                    AssemblyName = feature.GetType().Assembly.GetName().Name ?? manifest.Id,
                    RequiresZest = manifest.RequiresZest,
                    Dependencies = manifest.Dependencies,
                    Assets = manifest.Assets,
                    DisplayName = manifest.Name,
                    Description = manifest.Description,
                    ModuleKind = manifest.KindEnum
                });
            }
        }

        var widgets = services.GetService<IWidgetStrategyRegistry>();
        if (widgets is not null)
        {
            foreach (var strategy in widgets.Strategies)
            {
                var manifest = strategy.Manifest;
                list.Add(new ZestPackageDescriptor
                {
                    Id = manifest.Id,
                    Kind = ZestPackageKind.Widget,
                    Version = manifest.Version,
                    AssemblyName = strategy.GetType().Assembly.GetName().Name ?? manifest.Id,
                    RequiresZest = manifest.RequiresZest,
                    Dependencies = [],
                    Assets = manifest.Assets,
                    DisplayName = manifest.Label,
                    Description = manifest.Description,
                    ModuleKind = null
                });
            }
        }

        var themes = services.GetService<IZestThemeRegistry>();
        if (themes is not null)
        {
            foreach (var theme in themes.Themes)
            {
                var manifest = theme.Manifest;
                list.Add(new ZestPackageDescriptor
                {
                    Id = manifest.Id,
                    Kind = ZestPackageKind.Theme,
                    Version = manifest.Version,
                    AssemblyName = theme.GetType().Assembly.GetName().Name ?? manifest.Id,
                    RequiresZest = manifest.RequiresZest,
                    Dependencies = [],
                    Assets = manifest.Assets,
                    DisplayName = manifest.Name,
                    Description = manifest.Description,
                    ModuleKind = null
                });
            }
        }

        return list
            .OrderBy(p => p.Kind)
            .ThenBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
