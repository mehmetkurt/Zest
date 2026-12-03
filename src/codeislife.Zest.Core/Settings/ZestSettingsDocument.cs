using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>Yüklenmiş <c>zest.settings.json</c> belgesi.</summary>
public sealed class ZestSettingsDocument : IZestSettings
{
    private readonly IReadOnlyDictionary<string, JsonElement> _widgets;
    private readonly JsonElement? _chrome;

    public ZestSettingsDocument(
        string version,
        IReadOnlyDictionary<string, JsonElement> widgets,
        JsonElement? chrome = null)
    {
        Version = string.IsNullOrWhiteSpace(version) ? "0.0.0" : version;
        _widgets = widgets ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        _chrome = chrome;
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

        return ReadString(prop);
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

    public string? GetChromeString(string propertyName)
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object)
            return null;
        if (!_chrome.Value.TryGetProperty(propertyName, out var prop))
            return null;
        return ReadString(prop);
    }

    public IReadOnlyList<ZestChromeNavItem> GetHeaderNav(bool includeDisabled = false)
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object)
            return Array.Empty<ZestChromeNavItem>();
        if (!_chrome.Value.TryGetProperty("headerNav", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return Array.Empty<ZestChromeNavItem>();

        var list = new List<ZestChromeNavItem>();
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var label = GetObjectString(el, "label");
            var href = GetObjectString(el, "href");
            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(href))
                continue;
            var enabled = IsTruthy(GetObjectString(el, "enabled"), defaultWhenMissing: true, el, "enabled");
            if (!includeDisabled && !enabled)
                continue;
            list.Add(new ZestChromeNavItem
            {
                Label = label.Trim(),
                Href = href.Trim(),
                Enabled = enabled
            });
        }

        return list;
    }

    public ZestDisclosureBandSettings GetDisclosureBand()
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object
            || !_chrome.Value.TryGetProperty("disclosureBand", out var band)
            || band.ValueKind != JsonValueKind.Object)
        {
            return new ZestDisclosureBandSettings { Enabled = false };
        }

        return new ZestDisclosureBandSettings
        {
            Enabled = IsTruthy(GetObjectString(band, "enabled"), defaultWhenMissing: false, band, "enabled"),
            Text = GetObjectString(band, "text")?.Trim()
                  ?? "Bu sitede teklif formları için kişisel veri işlenir.",
            LinkLabel = GetObjectString(band, "linkLabel")?.Trim() ?? "KVKK aydınlatma",
            LinkHref = GetObjectString(band, "linkHref")?.Trim() ?? "/kvkk"
        };
    }

    private static string? ReadString(JsonElement prop) =>
        prop.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => prop.GetString(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Number => prop.GetRawText(),
            _ => prop.GetRawText()
        };

    private static string? GetObjectString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var prop))
            return null;
        return ReadString(prop);
    }

    private static bool IsTruthy(
        string? value,
        bool defaultWhenMissing,
        JsonElement obj,
        string propertyName)
    {
        if (!obj.TryGetProperty(propertyName, out var prop))
            return defaultWhenMissing;

        return prop.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String => !string.IsNullOrWhiteSpace(value)
                                   && (value.Equals("true", StringComparison.OrdinalIgnoreCase)
                                       || value.Equals("1", StringComparison.Ordinal)
                                       || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                                       || value.Equals("on", StringComparison.OrdinalIgnoreCase)),
            JsonValueKind.Number => prop.TryGetInt32(out var n) && n != 0,
            _ => defaultWhenMissing
        };
    }
}
