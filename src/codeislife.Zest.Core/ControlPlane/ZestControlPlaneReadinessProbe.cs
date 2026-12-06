using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Core.ControlPlane;

/// <inheritdoc cref="IZestReadinessProbe" />
public sealed class ZestControlPlaneReadinessProbe(
    IServiceProvider services,
    IOptions<ZestReadinessOptions> readinessOptions) : IZestReadinessProbe
{
    public async Task<ZestReadinessResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        var opts = readinessOptions.Value;
        var messages = new List<string>();
        var ready = true;
        IReadOnlyList<string> warmup = [];

        // CPH-D1 — process stopping ⇒ not-ready (proxy cutover öncesi)
        var processDrain = services.GetService<IZestProcessDrainState>();
        if (processDrain is { IsStopping: true })
        {
            ready = false;
            messages.Add("Process stopping/draining — trafik verme (CPH-D1).");
        }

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

        // CPH-R1 — CMS DB ping
        if (opts.RequireDbPing)
        {
            var connectivity = services.GetService<IZestCmsConnectivity>();
            if (connectivity is null)
            {
                ready = false;
                messages.Add("CMS connectivity yok — DB ping yapılamadı.");
            }
            else
            {
                var ping = await connectivity.PingAsync(cancellationToken).ConfigureAwait(false);
                messages.Add(ping.Message ?? (ping.Ok ? "DB ping OK." : "DB ping FAIL."));
                if (!ping.Ok)
                    ready = false;
            }
        }
        else
        {
            messages.Add("DB ping atlandı (RequireDbPing=false).");
        }

        // CPH-R1 — requiredSchemaVersion ↔ ledger
        var requiredSchema = await ResolveRequiredSchemaAsync(opts, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(requiredSchema))
        {
            var ledger = services.GetService<IMigrationLedger>();
            if (ledger is null)
            {
                ready = false;
                messages.Add($"Schema pin '{requiredSchema}' isteniyor ama IMigrationLedger yok.");
            }
            else
            {
                var ok = await SchemaMatchesAsync(ledger, requiredSchema, cancellationToken)
                    .ConfigureAwait(false);
                if (ok)
                {
                    messages.Add($"Schema pin OK: {requiredSchema}");
                }
                else
                {
                    ready = false;
                    messages.Add($"Schema pin uyuşmuyor: required={requiredSchema}");
                }
            }
        }
        else
        {
            messages.Add("Schema pin yok — atlandı.");
        }

        var assets = services.GetService<IZestAssetCatalog>();
        if (assets is not null)
        {
            var admin = await assets.GetWarmupUrlsAsync(ZestAssetSurface.Admin, cancellationToken)
                .ConfigureAwait(false);
            var pub = await assets.GetWarmupUrlsAsync(ZestAssetSurface.Public, cancellationToken)
                .ConfigureAwait(false);
            warmup = admin.Concat(pub).Distinct(StringComparer.Ordinal).ToArray();
            messages.Add($"Warm-up URL sayısı: {warmup.Count}");

            if (opts.WarmupHttpGet && warmup.Count > 0)
            {
                var warmupResult = await FetchWarmupAsync(opts, warmup, cancellationToken)
                    .ConfigureAwait(false);
                messages.Add(warmupResult.Message);
                if (!warmupResult.Ok && opts.WarmupFailureFailsReady)
                    ready = false;
            }
            else if (!opts.WarmupHttpGet)
            {
                messages.Add("Warm-up HTTP GET kapalı.");
            }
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

    private async Task<string?> ResolveRequiredSchemaAsync(
        ZestReadinessOptions opts,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(opts.RequiredSchemaVersion))
            return opts.RequiredSchemaVersion.Trim();

        if (string.IsNullOrWhiteSpace(opts.ReleaseManifestPath))
            return null;

        var path = opts.ReleaseManifestPath.Trim();
        if (!File.Exists(path))
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();
        var manifest = ZestReleaseManifestParser.ParseFile(path);
        return string.IsNullOrWhiteSpace(manifest.RequiredSchemaVersion)
            ? null
            : manifest.RequiredSchemaVersion.Trim();
    }

    private static async Task<bool> SchemaMatchesAsync(
        IMigrationLedger ledger,
        string required,
        CancellationToken cancellationToken)
    {
        if (await ledger.HasAsync(required, cancellationToken).ConfigureAwait(false))
            return true;

        var entries = await ledger.ListAsync(cancellationToken).ConfigureAwait(false);
        return entries.Any(e =>
            string.Equals(e.Id, required, StringComparison.OrdinalIgnoreCase)
            || string.Equals(e.Version, required, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<(bool Ok, string Message)> FetchWarmupAsync(
        ZestReadinessOptions opts,
        IReadOnlyList<string> urls,
        CancellationToken cancellationToken)
    {
        var max = Math.Clamp(opts.WarmupMaxUrls, 1, 64);
        var timeout = Math.Clamp(opts.WarmupTimeoutMs, 100, 30_000);
        var selected = urls.Take(max).ToArray();
        var okCount = 0;
        var failCount = 0;
        var skipped = 0;

        using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(timeout) };
        Uri? baseUri = null;
        if (!string.IsNullOrWhiteSpace(opts.WarmupBaseUrl)
            && Uri.TryCreate(opts.WarmupBaseUrl.Trim(), UriKind.Absolute, out var parsed))
        {
            baseUri = parsed;
        }

        foreach (var raw in selected)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!TryResolveWarmupUri(raw, baseUri, out var uri))
            {
                skipped++;
                continue;
            }

            try
            {
                using var response = await http.GetAsync(uri, cancellationToken).ConfigureAwait(false);
                if ((int)response.StatusCode is >= 200 and < 400)
                    okCount++;
                else
                    failCount++;
            }
            catch
            {
                failCount++;
            }
        }

        var ok = failCount == 0 && (okCount > 0 || skipped == selected.Length);
        return (
            ok,
            $"Warm-up GET: ok={okCount} fail={failCount} skipped={skipped} (max={max}, timeoutMs={timeout}).");
    }

    private static bool TryResolveWarmupUri(string raw, Uri? baseUri, out Uri uri)
    {
        uri = null!;
        if (Uri.TryCreate(raw, UriKind.Absolute, out var absolute))
        {
            uri = absolute;
            return true;
        }

        if (baseUri is null)
            return false;

        return Uri.TryCreate(baseUri, raw, out uri!);
    }
}
