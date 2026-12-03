using System.Reflection;
using System.Text;
using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>Gömülü <c>zest.settings.json</c> okuyucu.</summary>
public static class ZestSettingsLoader
{
    public const string FileName = "zest.settings.json";
    public const string LogicalName = "zest.settings.json";

    /// <summary>Core assembly gömülü ayarları yükler.</summary>
    public static ZestSettingsDocument LoadEmbedded(Assembly? assembly = null)
    {
        assembly ??= typeof(ZestSettingsLoader).Assembly;
        var names = assembly.GetManifestResourceNames();
        var resourceName = names.FirstOrDefault(n =>
            string.Equals(n, LogicalName, StringComparison.OrdinalIgnoreCase))
            ?? names.FirstOrDefault(n =>
                n.EndsWith("." + FileName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(n, FileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
            throw new InvalidOperationException($"{FileName} gömülü kaynak bulunamadı.");

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"{FileName} stream açılamadı.");
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var json = reader.ReadToEnd();
        return Parse(json);
    }

    /// <summary>JSON metinden ayar belgesi.</summary>
    public static ZestSettingsDocument Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        var root = doc.RootElement;
        var version = root.TryGetProperty("version", out var ver) && ver.ValueKind == JsonValueKind.String
            ? ver.GetString() ?? "0.0.0"
            : "0.0.0";

        var widgets = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("widgets", out var widgetsEl) && widgetsEl.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in widgetsEl.EnumerateObject())
                widgets[prop.Name] = prop.Value.Clone();
        }

        JsonElement? chrome = null;
        if (root.TryGetProperty("chrome", out var chromeEl) && chromeEl.ValueKind == JsonValueKind.Object)
            chrome = chromeEl.Clone();

        return new ZestSettingsDocument(version, widgets, chrome);
    }
}
