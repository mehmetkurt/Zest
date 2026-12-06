using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.ControlPlane;

/// <inheritdoc cref="IZestReleasePreflight" />
public sealed class ZestReleasePreflight(IServiceProvider services) : IZestReleasePreflight
{
    public async Task<ZestReleasePreflightResult> RunAsync(
        ZestReleaseManifest manifest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        var messages = new List<string>();
        var passed = true;

        if (!ZestReleaseManifestParser.ChecksumMatches(manifest))
        {
            passed = false;
            messages.Add(
                $"Checksum uyuşmuyor: beklenen {ZestReleaseManifestParser.ComputeContentChecksum(manifest)}, " +
                $"manifest={manifest.Checksum}");
        }
        else if (!string.IsNullOrWhiteSpace(manifest.Checksum))
        {
            messages.Add("Checksum OK.");
        }
        else
        {
            messages.Add("Checksum yok — atlandı.");
        }

        messages.Add($"Release {manifest.ReleaseId} · host {manifest.HostVersion} · contracts {manifest.ContractsVersion}");

        // CPH-S1 — requiredSchemaVersion enforce (log-only değil)
        passed &= await ValidateRequiredSchemaAsync(manifest, messages, cancellationToken)
            .ConfigureAwait(false);

        // ZD-EMC — Expand–Migrate–Contract checklist
        passed &= await ValidateExpandMigrateContractAsync(manifest, messages, cancellationToken)
            .ConfigureAwait(false);

        var plane = services.GetService<IZestPackageControlPlane>();
        if (plane is null)
        {
            messages.Add("Control Plane yok — paket pin doğrulaması atlandı.");
            messages.Add(passed ? "Release preflight geçti." : "Release preflight başarısız.");
            return new ZestReleasePreflightResult(passed, messages);
        }

        passed &= ValidatePins(
            manifest.Modules,
            ZestPackageKind.Module,
            plane,
            messages,
            cancellationToken);

        passed &= ValidatePins(
            manifest.Widgets,
            ZestPackageKind.Widget,
            plane,
            messages,
            cancellationToken);

        passed &= ValidateModuleDependencies(manifest.Modules, messages, cancellationToken);
        passed &= DetectWidgetTypeConflicts(plane, messages, cancellationToken);
        passed &= DetectDuplicateIds(manifest, messages);

        messages.Add(passed ? "Release preflight geçti." : "Release preflight başarısız.");
        return new ZestReleasePreflightResult(passed, messages);
    }

    private async Task<bool> ValidateRequiredSchemaAsync(
        ZestReleaseManifest manifest,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(manifest.RequiredSchemaVersion))
        {
            messages.Add("requiredSchemaVersion yok — atlandı.");
            return true;
        }

        var required = manifest.RequiredSchemaVersion.Trim();
        var ledger = services.GetService<IMigrationLedger>();
        if (ledger is null)
        {
            messages.Add(
                $"requiredSchemaVersion={required} ama IMigrationLedger yok — enforce FAIL (CPH-S1).");
            return false;
        }

        if (await ledger.HasAsync(required, cancellationToken).ConfigureAwait(false))
        {
            messages.Add($"requiredSchemaVersion OK (ledger id): {required}");
            return true;
        }

        var entries = await ledger.ListAsync(cancellationToken).ConfigureAwait(false);
        if (entries.Any(e =>
                string.Equals(e.Id, required, StringComparison.OrdinalIgnoreCase)
                || string.Equals(e.Version, required, StringComparison.OrdinalIgnoreCase)))
        {
            messages.Add($"requiredSchemaVersion OK (ledger version): {required}");
            return true;
        }

        messages.Add($"requiredSchemaVersion uyuşmuyor / eksik: {required} (CPH-S1 enforce).");
        return false;
    }

    private async Task<bool> ValidateExpandMigrateContractAsync(
        ZestReleaseManifest manifest,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        var checklist = services.GetService<IZestExpandMigrateContractChecklist>();
        if (checklist is null)
        {
            messages.Add("EMC checklist kayıtlı değil — atlandı.");
            return true;
        }

        var result = await checklist.EvaluateAsync(manifest, cancellationToken).ConfigureAwait(false);
        messages.AddRange(result.Messages);
        if (result.ChecklistItems.Count > 0 && manifest.SchemaPhase != ZestSchemaPhase.None)
            messages.Add($"EMC checklist maddeleri: {result.ChecklistItems.Count}");

        return result.Passed;
    }

    private static bool ValidatePins(
        IReadOnlyList<ZestReleasePackagePin> pins,
        ZestPackageKind kind,
        IZestPackageControlPlane plane,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        var ok = true;
        foreach (var pin in pins)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var descriptor = plane.Get(pin.Id);
            if (descriptor is null)
            {
                ok = false;
                messages.Add($"Eksik {kind}: {pin.Id}@{pin.Version}");
                continue;
            }

            if (descriptor.Kind != kind)
            {
                ok = false;
                messages.Add($"Tür uyuşmazlığı: {pin.Id} manifest={kind}, catalog={descriptor.Kind}");
                continue;
            }

            if (!string.Equals(descriptor.Version, pin.Version, StringComparison.OrdinalIgnoreCase))
            {
                ok = false;
                messages.Add(
                    $"Sürüm uyuşmazlığı: {pin.Id} pin={pin.Version}, catalog={descriptor.Version}");
                continue;
            }

            messages.Add($"Pin OK: {kind} {pin.Id}@{pin.Version}");
        }

        return ok;
    }

    private static bool ValidateModuleDependencies(
        IReadOnlyList<ZestReleasePackagePin> modules,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        var ok = true;
        var ids = modules.Select(m => m.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var module in modules)
        {
            cancellationToken.ThrowIfCancellationRequested();
            foreach (var dep in module.Dependencies)
            {
                if (!ids.Contains(dep))
                {
                    ok = false;
                    messages.Add($"Eksik bağımlılık (release pin): {module.Id} → {dep}");
                }
            }
        }

        // Döngü tespiti (release pin grafiği)
        try
        {
            TopologicalCheck(modules);
            messages.Add("Module bağımlılık grafiği döngüsüz.");
        }
        catch (InvalidOperationException ex)
        {
            ok = false;
            messages.Add(ex.Message);
        }

        return ok;
    }

    private static void TopologicalCheck(IReadOnlyList<ZestReleasePackagePin> modules)
    {
        var byId = modules.ToDictionary(m => m.Id, StringComparer.OrdinalIgnoreCase);
        var visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Visit(string id)
        {
            if (visited.Contains(id))
                return;
            if (!visiting.Add(id))
                throw new InvalidOperationException($"Circular module dependency involving '{id}'.");
            if (!byId.TryGetValue(id, out var module))
            {
                visiting.Remove(id);
                return;
            }

            foreach (var dep in module.Dependencies)
                Visit(dep);

            visiting.Remove(id);
            visited.Add(id);
        }

        foreach (var module in modules.OrderBy(m => m.Id, StringComparer.OrdinalIgnoreCase))
            Visit(module.Id);
    }

    private bool DetectWidgetTypeConflicts(
        IZestPackageControlPlane plane,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var widgets = plane.GetByKind(ZestPackageKind.Widget);
        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var ok = true;

        foreach (var widget in widgets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (seen.TryGetValue(widget.Id, out var other))
            {
                ok = false;
                messages.Add($"Widget tip çakışması: {widget.Id} ({other} vs {widget.AssemblyName})");
            }
            else
            {
                seen[widget.Id] = widget.AssemblyName;
            }
        }

        // Strategy registry çift kayıt (aynı tip)
        var registry = services.GetService<IWidgetStrategyRegistry>();
        if (registry is not null)
        {
            var typeCounts = registry.Strategies
                .GroupBy(s => s.WidgetType, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .ToArray();
            foreach (var group in typeCounts)
            {
                ok = false;
                messages.Add($"Widget strategy çakışması: {group.Key} ×{group.Count()}");
            }
        }

        if (ok)
            messages.Add("Widget tip çakışması yok.");

        return ok;
    }

    private static bool DetectDuplicateIds(ZestReleaseManifest manifest, List<string> messages)
    {
        var ok = true;
        var all = manifest.Modules.Select(m => ("module", m.Id))
            .Concat(manifest.Widgets.Select(w => ("widget", w.Id)));
        foreach (var group in all.GroupBy(x => x.Item2, StringComparer.OrdinalIgnoreCase))
        {
            if (group.Count() <= 1)
                continue;
            ok = false;
            messages.Add($"Yinelenen pin id: {group.Key}");
        }

        return ok;
    }
}
