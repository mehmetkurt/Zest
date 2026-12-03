using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfPaneAssignmentRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IPaneAssignmentRepository
{
    public async Task<PaneAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.PaneAssignments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<PaneAssignment>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.PaneAssignments
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return records
            .OrderBy(p => p.ZoneId, StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p.SortOrder)
            .ThenBy(p => p.CreatedAtUtc)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task<IReadOnlyList<PaneAssignment>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneId);
        var normalized = zoneId.Trim();

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.PaneAssignments
            .AsNoTracking()
            .Where(p => p.ZoneId == normalized)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return records
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.CreatedAtUtc)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.PaneAssignments.AnyAsync(p => p.Id == assignment.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Pane assignment '{assignment.Id}' already exists.");

        db.PaneAssignments.Add(PersistenceMapper.ToRecord(assignment));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var record = await db.PaneAssignments
            .FirstOrDefaultAsync(p => p.Id == assignment.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Pane assignment '{assignment.Id}' was not found.");

        PersistenceMapper.CopyToRecord(assignment, record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.PaneAssignments
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
            return;

        db.PaneAssignments.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
