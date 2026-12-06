using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.ControlPlane;

/// <inheritdoc cref="IZestReadinessProbe" />
public sealed class ZestControlPlaneReadinessProbe(IServiceProvider services) : IZestReadinessProbe
{
    public async Task<ZestReadinessResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        var messages = new List<string>();
        var ready = true;
        IReadOnlyList<string> warmup = [];

        var plane = services.GetService<IZestPackageControlPlane>();
        if (plane is null)
        {
            ready = false;
            messages.Add("Control Plane kayıtlı değil.");
        }
        else
        {
            var packages = plane.Packages;
            messages.Add($"Catalog paket sayısı: {packages.Count}");

            var draining = packages
                .Where(p => p.Kind == ZestPackageKind.Module && plane.IsDraining(p.Id))
                .Select(p => p.Id)
                .ToArray();

            if (draining.Length > 0)
            {
                ready = false;
                messages.Add($"Draining (trafik dışı): {string.Join(", ", draining)}");
            }
            else
            {
                messages.Add("Drain yok — process traffic için uygun.");
            }

            var modules = plane.GetByKind(ZestPackageKind.Module);
            var liveModules = modules.Count(m => plane.IsActive(m.Id));
            messages.Add($"Live module: {liveModules}/{modules.Count}");
        }

        var features = services.GetService<IZestFeatureRegistry>();
        if (features is not null)
        {
            var retired = features.Features
                .Where(f => features.GetState(f.Manifest.Id) == ZestFeatureState.Retired)
                .Select(f => f.Manifest.Id)
                .ToArray();
            if (retired.Length > 0)
            {
                ready = false;
                messages.Add($"Retired module var: {string.Join(", ", retired)}");
            }
        }

        // CPH-DB0 — dual-host shared-CS/Provider
        var sharedCms = services.GetService<IZestSharedCmsGuard>();
        if (sharedCms is not null)
        {
            var cms = await sharedCms.EvaluateAsync(cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(cms.Message))
                messages.Add(cms.Message);
            if (cms.Enabled && !cms.Consistent)
                ready = false;
        }
        else
        {
            messages.Add("Shared-CMS guard yok — drift kontrolü atlandı.");
        }

        var assets = services.GetService<IZestAssetCatalog>();
        if (assets is not null)
        {
            // Host bilmiyoruz — her iki yüzey için warm-up URL topla (readiness teşhisi)
            var admin = await assets.GetWarmupUrlsAsync(ZestAssetSurface.Admin, cancellationToken)
                .ConfigureAwait(false);
            var pub = await assets.GetWarmupUrlsAsync(ZestAssetSurface.Public, cancellationToken)
                .ConfigureAwait(false);
            warmup = admin.Concat(pub).Distinct(StringComparer.Ordinal).ToArray();
            messages.Add($"Warm-up URL sayısı: {warmup.Count}");
        }
        else
        {
            messages.Add("Asset catalog yok — warm-up atlandı.");
        }

        messages.Add(ready
            ? "Readiness OK (process Blue-Green; hot-swap OUT)."
            : "Readiness FAIL — trafik verme.");

        return new ZestReadinessResult(ready, messages, warmup);
    }
}
