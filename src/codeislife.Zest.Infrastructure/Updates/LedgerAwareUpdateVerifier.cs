using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>Smoke verify: ledger tutarlılığı + pending migration yok kontrolü.</summary>
public sealed class LedgerAwareUpdateVerifier(
    IMigrationLedger ledger,
    IEnumerable<ISchemaMigration> migrations) : IUpdateVerifier
{
    public async Task<VerifyResult> VerifyAsync(CancellationToken cancellationToken = default)
    {
        var messages = new List<string>();
        var registered = migrations.ToArray();
        var applied = await ledger.ListAsync(cancellationToken).ConfigureAwait(false);
        var appliedIds = applied.Select(e => e.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in applied)
        {
            if (!registered.Any(m => m.Id.Equals(entry.Id, StringComparison.OrdinalIgnoreCase)))
            {
                messages.Add($"Ledger’da bilinmeyen migration: {entry.Id}");
                return new VerifyResult(false, messages);
            }
        }

        var pending = registered
            .Where(m => !appliedIds.Contains(m.Id))
            .Select(m => m.Id)
            .ToArray();

        if (pending.Length > 0)
        {
            messages.Add($"Bekleyen migration: {string.Join(", ", pending)}");
            return new VerifyResult(false, messages);
        }

        messages.Add($"Verify OK — {applied.Count} migration ledger’da.");
        return new VerifyResult(true, messages);
    }
}
