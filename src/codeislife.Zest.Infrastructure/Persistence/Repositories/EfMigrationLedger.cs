using codeislife.Zest.Core.Updates;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

/// <summary>EF-backed migration ledger — EnsureCreated / sessiz schema drift yok.</summary>
public sealed class EfMigrationLedger(IDbContextFactory<ZestDbContext> dbFactory) : IMigrationLedger
{
    public async Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await db.MigrationLedger
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // SQLite: DateTimeOffset ORDER BY desteklenmez — istemci tarafı sıralama
        return rows
            .OrderBy(e => e.AppliedAtUtc)
            .ThenBy(e => e.Id, StringComparer.OrdinalIgnoreCase)
            .Select(e => new MigrationLedgerEntry(e.Id, e.Version, e.AppliedAtUtc))
            .ToList();
    }

    public async Task<bool> HasAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        return await db.MigrationLedger
            .AsNoTracking()
            .AnyAsync(e => e.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task RecordAsync(string id, string version, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        if (await db.MigrationLedger.AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Migration already recorded: {id}");

        db.MigrationLedger.Add(new MigrationLedgerRecord
        {
            Id = id.Trim(),
            Version = version.Trim(),
            AppliedAtUtc = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var row = await db.MigrationLedger
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (row is null)
            return;

        db.MigrationLedger.Remove(row);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
