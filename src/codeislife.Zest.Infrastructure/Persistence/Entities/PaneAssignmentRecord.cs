namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class PaneAssignmentRecord
{
    public Guid Id { get; set; }
    public string ZoneId { get; set; } = string.Empty;
    public string WidgetType { get; set; } = string.Empty;
    public string? ConfigJson { get; set; }
    public int SortOrder { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
