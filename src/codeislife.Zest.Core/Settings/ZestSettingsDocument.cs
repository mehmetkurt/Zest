using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>Yüklenmiş <c>zest.settings.json</c> belgesi.</summary>
public sealed class ZestSettingsDocument : IZestSettings
{
    private readonly IReadOnlyDictionary<string, JsonElement> _widgets;

    public ZestSettingsDocument(string version, IReadOnlyDictionary<string, JsonElement> widgets)
    {
        Version = string.IsNullOrWhiteSpace(version) ? "0.0.0" : version;
        _widgets = widgets ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
    }

    public string Version { get; }

    public JsonElement? GetWidgetDefaults(string widgetType)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
            return null;
        return _widgets.TryGetValue(widgetType.Trim(), out var el) ? el : null;
    }

    public string? GetWidgetString(string widgetType, string propertyName)
    {
        var defaults = GetWidgetDefaults(widgetType);
        if (defaults is null || defaults.Value.ValueKind != JsonValueKind.Object)
            return null;
        if (!defaults.Value.TryGetProperty(propertyName, out var prop))
            return null;

        return prop.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => prop.GetString(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Number => prop.GetRawText(),
            _ => prop.GetRawText()
        };
    }

    public IReadOnlyList<JsonElement> GetWidgetArray(string widgetType, string propertyName)
    {
        var defaults = GetWidgetDefaults(widgetType);
        if (defaults is null || defaults.Value.ValueKind != JsonValueKind.Object)
            return Array.Empty<JsonElement>();
        if (!defaults.Value.TryGetProperty(propertyName, out var prop) || prop.ValueKind != JsonValueKind.Array)
            return Array.Empty<JsonElement>();

        var list = new List<JsonElement>();
        foreach (var item in prop.EnumerateArray())
            list.Add(item.Clone());
        return list;
    }
}
