namespace codeislife.Zest.Domain.Themes;

/// <summary>Pane assignment kalıcılık sözleşmesi.</summary>
public interface IPaneAssignmentRepository
{
    Task<PaneAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaneAssignment>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaneAssignment>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default);

    Task AddAsync(PaneAssignment assignment, CancellationToken cancellationToken = default);

    Task UpdateAsync(PaneAssignment assignment, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
