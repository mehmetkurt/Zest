using System.Text.Json;

namespace codeislife.Zest.Core.Widgets;

/// <summary>Widget <c>configJson</c> okuma yardımcıları (strategy’ler arası).</summary>
public static class WidgetConfigReader
{
    public static string? ReadString(string? configJson, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            if (!doc.RootElement.TryGetProperty(propertyName, out var prop))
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
        catch (JsonException)
        {
            return null;
        }
    }

    public static JsonElement? TryGetProperty(string? configJson, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            if (!doc.RootElement.TryGetProperty(propertyName, out var prop))
                return null;
            return prop.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? GetObjectString(JsonElement obj, string name)
    {
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(name, out var prop))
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
}
