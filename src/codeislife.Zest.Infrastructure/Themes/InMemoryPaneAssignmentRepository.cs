using System.Collections.Concurrent;
using codeislife.Zest.Domain.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>Test / stub pane assignment deposu.</summary>
public sealed class InMemoryPaneAssignmentRepository : IPaneAssignmentRepository
{
    private readonly ConcurrentDictionary<Guid, PaneAssignment> _items = new();

    public Task<PaneAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<IReadOnlyList<PaneAssignment>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<PaneAssignment> list = _items.Values
            .OrderBy(a => a.ZoneId, StringComparer.OrdinalIgnoreCase)
            .ThenBy(a => a.SortOrder)
            .ThenBy(a => a.CreatedAtUtc)
            .ToList();
        return Task.FromResult(list);
    }

    public Task<IReadOnlyList<PaneAssignment>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneId);
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<PaneAssignment> list = _items.Values
            .Where(a => string.Equals(a.ZoneId, zoneId.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.CreatedAtUtc)
            .ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_items.TryAdd(assignment.Id, assignment))
            throw new InvalidOperationException($"Pane assignment '{assignment.Id}' already exists.");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_items.ContainsKey(assignment.Id))
            throw new InvalidOperationException($"Pane assignment '{assignment.Id}' was not found.");

        _items[assignment.Id] = assignment;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
