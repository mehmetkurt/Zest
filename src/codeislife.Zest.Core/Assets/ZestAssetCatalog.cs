using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Assets;

/// <inheritdoc cref="IZestAssetCatalog" />
/// <remarks>
/// CP4: birincil upstream <see cref="IZestPackageControlPlane"/> (aktif paketler).
/// Control Plane yoksa legacy Feature/Widget registry fallback (breaking yok).
/// </remarks>
public sealed class ZestAssetCatalog(
    IZestAssetUrlBuilder urlBuilder,
    IServiceProvider services) : IZestAssetCatalog
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ZestCatalogAsset>> GetForSurfaceAsync(
        ZestAssetSurface hostSurface,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<ZestCatalogAsset>>(Collect(hostSurface));
    }

    /// <inheritdoc />
    public bool HasSurface(ZestAssetSurface hostSurface) =>
        Collect(hostSurface).Any(a =>
            a.Asset.Kind is ZestAssetKind.Css or ZestAssetKind.Js);

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetWarmupUrlsAsync(
        ZestAssetSurface hostSurface,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var urls = Collect(hostSurface)
            .Where(a => a.Asset.Kind is ZestAssetKind.Css or ZestAssetKind.Js)
            .Select(a => a.Url)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return Task.FromResult<IReadOnlyList<string>>(urls);
    }

    private List<ZestCatalogAsset> Collect(ZestAssetSurface hostSurface)
    {
        var plane = services.GetService<IZestPackageControlPlane>();
        if (plane is not null)
            return CollectFromControlPlane(plane, hostSurface);

        return CollectLegacy(hostSurface);
    }

    private List<ZestCatalogAsset> CollectFromControlPlane(
        IZestPackageControlPlane plane,
        ZestAssetSurface hostSurface)
    {
        var list = new List<ZestCatalogAsset>();

        foreach (var package in plane.Packages)
        {
            if (package.Kind is ZestPackageKind.Theme)
                continue;

            if (!plane.IsActive(package.Id))
                continue;

            var sourceKind = package.Kind switch
            {
                ZestPackageKind.Module => "module",
                ZestPackageKind.Widget => "widget",
                _ => package.Kind.ToString().ToLowerInvariant()
            };

            AppendAssets(
                list,
                package.Assets,
                hostSurface,
                sourceKind,
                package.Id,
                package.AssemblyName,
                package.Version);
        }

        return Sort(list);
    }

    private List<ZestCatalogAsset> CollectLegacy(ZestAssetSurface hostSurface)
    {
        var list = new List<ZestCatalogAsset>();

        var features = services.GetService<IZestFeatureRegistry>();
        if (features is not null)
        {
            foreach (var feature in features.Features)
            {
                if (!features.IsActivated(feature.Manifest.Id))
                    continue;

                var assemblyName = feature.GetType().Assembly.GetName().Name ?? feature.Manifest.Id;
                AppendAssets(
                    list,
                    feature.Manifest.Assets,
                    hostSurface,
                    sourceKind: "module",
                    sourceId: feature.Manifest.Id,
                    assemblyName,
                    feature.Manifest.Version);
            }
        }

        var widgets = services.GetService<IWidgetStrategyRegistry>();
        if (widgets is not null)
        {
            foreach (var strategy in widgets.Strategies)
            {
                var manifest = strategy.Manifest;
                var assemblyName = strategy.GetType().Assembly.GetName().Name ?? manifest.Id;
                AppendAssets(
                    list,
                    manifest.Assets,
                    hostSurface,
                    sourceKind: "widget",
                    sourceId: manifest.Id,
                    assemblyName,
                    manifest.Version);
            }
        }

        return Sort(list);
    }

    private static List<ZestCatalogAsset> Sort(List<ZestCatalogAsset> list) =>
        list
            .OrderBy(a => a.Asset.Order)
            .ThenBy(a => a.SourceId, StringComparer.OrdinalIgnoreCase)
            .ThenBy(a => a.Asset.Path, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private void AppendAssets(
        List<ZestCatalogAsset> list,
        IReadOnlyList<ZestAssetDocument> assets,
        ZestAssetSurface hostSurface,
        string sourceKind,
        string sourceId,
        string assemblyName,
        string version)
    {
        foreach (var asset in assets)
        {
            if (!ZestAssetSurfaces.Matches(asset.Surface, hostSurface))
                continue;

            list.Add(new ZestCatalogAsset
            {
                Asset = asset,
                SourceKind = sourceKind,
                SourceId = sourceId,
                AssemblyName = assemblyName,
                ManifestVersion = version,
                Url = urlBuilder.BuildUrl(assemblyName, asset.Path, version)
            });
        }
    }
}
