using codeislife.Zest.Core.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Core.ControlPlane;

/// <inheritdoc cref="IZestExpandMigrateContractChecklist" />
public sealed class ZestExpandMigrateContractChecklist(
    IServiceProvider services,
    IOptions<ZestExpandMigrateContractOptions>? options = null) : IZestExpandMigrateContractChecklist
{
    public async Task<ZestExpandMigrateContractResult> EvaluateAsync(
        ZestReleaseManifest manifest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        var opts = options?.Value ?? new ZestExpandMigrateContractOptions();
        var messages = new List<string>();
        var checklist = BuildStaticChecklist();
        var phase = manifest.SchemaPhase;

        if (phase == ZestSchemaPhase.None)
        {
            messages.Add("schemaPhase yok — EMC checklist atlandı (yalnız requiredSchemaVersion yolu).");
            return new ZestExpandMigrateContractResult(true, messages, checklist);
        }

        messages.Add($"EMC schemaPhase={phase}.");

        return phase switch
        {
            ZestSchemaPhase.Expand => EvaluateExpand(messages, checklist),
            ZestSchemaPhase.Migrate => await EvaluateMigrateAsync(manifest, messages, checklist, cancellationToken)
                .ConfigureAwait(false),
            ZestSchemaPhase.Contract => EvaluateContract(opts, messages, checklist),
            _ => new ZestExpandMigrateContractResult(
                false,
                [.. messages, $"Bilinmeyen schemaPhase: {phase}"],
                checklist)
        };
    }

    private static ZestExpandMigrateContractResult EvaluateExpand(
        List<string> messages,
        IReadOnlyList<string> checklist)
    {
        messages.Add("Expand: geriye uyumlu ekleme beklenir; eski slot çalışmaya devam edebilir.");
        messages.Add("Expand checklist OK (Contract bu release’te yok).");
        return new ZestExpandMigrateContractResult(true, messages, checklist);
    }

    private async Task<ZestExpandMigrateContractResult> EvaluateMigrateAsync(
        ZestReleaseManifest manifest,
        List<string> messages,
        IReadOnlyList<string> checklist,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(manifest.RequiredSchemaVersion))
        {
            messages.Add("Migrate: requiredSchemaVersion zorunlu (EMC).");
            return new ZestExpandMigrateContractResult(false, messages, checklist);
        }

        var ledger = services.GetService<IMigrationLedger>();
        if (ledger is null)
        {
            messages.Add("Migrate: IMigrationLedger yok — EMC FAIL.");
            return new ZestExpandMigrateContractResult(false, messages, checklist);
        }

        // Migrate aşaması: hedef schema henüz yazılmamış olabilir; Expand pin varsa veya
        // required id ledger’da ise geç. Yoksa uyarı+fail (kontrollü job öncesi).
        var required = manifest.RequiredSchemaVersion.Trim();
        var has = await ledger.HasAsync(required, cancellationToken).ConfigureAwait(false);
        if (!has)
        {
            var entries = await ledger.ListAsync(cancellationToken).ConfigureAwait(false);
            has = entries.Any(e =>
                string.Equals(e.Id, required, StringComparison.OrdinalIgnoreCase)
                || string.Equals(e.Version, required, StringComparison.OrdinalIgnoreCase));
        }

        if (!has)
        {
            messages.Add(
                $"Migrate: hedef schema '{required}' ledger’da yok — önce Expand migration/job (EMC).");
            return new ZestExpandMigrateContractResult(false, messages, checklist);
        }

        messages.Add($"Migrate: schema '{required}' ledger’da — backfill/job yolu açılabilir.");
        return new ZestExpandMigrateContractResult(true, messages, checklist);
    }

    private static ZestExpandMigrateContractResult EvaluateContract(
        ZestExpandMigrateContractOptions opts,
        List<string> messages,
        IReadOnlyList<string> checklist)
    {
        var ok = true;
        if (!opts.AllowContract)
        {
            ok = false;
            messages.Add(
                "Contract: Zest:Schema:AllowContract=false — kör Contract engellendi (ZD-EMC).");
        }

        if (!opts.OldSlotDrained)
        {
            ok = false;
            messages.Add("Contract: OldSlotDrained=false — eski slot drain/cutover tamam değil.");
        }

        if (!opts.RollbackWindowClosed)
        {
            ok = false;
            messages.Add("Contract: RollbackWindowClosed=false — rollback penceresi açık.");
        }

        if (ok)
            messages.Add("Contract checklist OK (AllowContract + drain + rollback kapalı).");

        return new ZestExpandMigrateContractResult(ok, messages, checklist);
    }

    private static IReadOnlyList<string> BuildStaticChecklist() =>
    [
        "Expand PR: geriye uyumlu DDL; eski process bozulmaz",
        "Blue-Green: idle slot ready=200 + smoke",
        "Proxy cutover → eski slot drain (CPH-D1)",
        "Migrate job/pipeline (tek migrator; startup Migrate ≠ Contract)",
        "requiredSchemaVersion ledger’da (CPH-S1)",
        "Gözlem penceresi + metric gate (ZD-OTel)",
        "Contract yalnız AllowContract + OldSlotDrained + RollbackWindowClosed"
    ];
}
