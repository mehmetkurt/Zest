namespace codeislife.Zest.Domain.Themes;

/// <summary>
/// Global pane/region assignment — tema zone'una widget bağlar (Content zone hariç).
/// </summary>
public sealed class PaneAssignment
{
    private PaneAssignment()
    {
    }

    public Guid Id { get; private set; }

    public string ZoneId { get; private set; } = string.Empty;

    public string WidgetType { get; private set; } = string.Empty;

    public string? ConfigJson { get; private set; }

    public int SortOrder { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static PaneAssignment Create(
        string zoneId,
        string widgetType,
        string? configJson = null,
        int sortOrder = 0,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneId);
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);

        var now = utcNow ?? DateTimeOffset.UtcNow;
        return new PaneAssignment
        {
            Id = id ?? Guid.NewGuid(),
            ZoneId = zoneId.Trim(),
            WidgetType = widgetType.Trim(),
            ConfigJson = NormalizeConfig(configJson),
            SortOrder = sortOrder,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void Update(
        string widgetType,
        string? configJson,
        int sortOrder,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);

        WidgetType = widgetType.Trim();
        ConfigJson = NormalizeConfig(configJson);
        SortOrder = sortOrder;
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    public static PaneAssignment Rehydrate(
        Guid id,
        string zoneId,
        string widgetType,
        string? configJson,
        int sortOrder,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc)
    {
        return new PaneAssignment
        {
            Id = id,
            ZoneId = zoneId,
            WidgetType = widgetType,
            ConfigJson = configJson,
            SortOrder = sortOrder,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
    }

    private static string? NormalizeConfig(string? configJson)
        => string.IsNullOrWhiteSpace(configJson) ? null : configJson.Trim();
}
