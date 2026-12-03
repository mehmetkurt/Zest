namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Global pane/region assignment DTO — tema zone'una widget ataması (canvas yerine geçmez).
/// </summary>
public sealed class PaneAssignmentDocument
{
    public required Guid Id { get; init; }

    /// <summary>Tema zone id (Header / Footer / Pane; Content değil).</summary>
    public required string ZoneId { get; init; }

    public required string WidgetType { get; init; }

    public string? ConfigJson { get; init; }

    public int SortOrder { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; }

    public DateTimeOffset UpdatedAtUtc { get; init; }
}
