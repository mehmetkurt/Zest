namespace codeislife.Zest.Core.Themes;

/// <summary>Yeni veya güncellenen pane assignment girişi.</summary>
public sealed class PaneAssignmentInput
{
    /// <summary>Tema zone id — Content zone atanamaz.</summary>
    public required string ZoneId { get; init; }

    public required string WidgetType { get; init; }

    public string? ConfigJson { get; init; }

    public int SortOrder { get; init; }
}
