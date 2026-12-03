using System.Reflection;
using System.Text;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Gömülü widget markup şablonu okuyucu.
/// Kaynak adı: <c>zest.widget.templates.{widgetType}.html</c> (LogicalName) veya
/// <c>*.templates.widgets.{widgetType}.html</c>.
/// </summary>
public static class WidgetMarkupTemplateLoader
{
    public const string LogicalNamePrefix = "zest.widget.templates.";
    public const string LogicalNameSuffix = ".html";

    /// <summary>
    /// Assembly’de widget tipi için şablon varsa içeriğini döner.
    /// </summary>
    public static string? TryLoad(Assembly assembly, string widgetType)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        if (string.IsNullOrWhiteSpace(widgetType))
            return null;

        var id = widgetType.Trim();
        var logical = LogicalNamePrefix + id + LogicalNameSuffix;
        var names = assembly.GetManifestResourceNames();

        var resourceName = names.FirstOrDefault(n =>
            string.Equals(n, logical, StringComparison.OrdinalIgnoreCase));

        resourceName ??= names.FirstOrDefault(n =>
            n.EndsWith($".templates.widgets.{id}.html", StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
            return null;

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
            return null;

        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var text = reader.ReadToEnd();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    /// <summary>csproj LogicalName için kararlı kaynak adı.</summary>
    public static string LogicalNameFor(string widgetType) =>
        LogicalNamePrefix + widgetType.Trim() + LogicalNameSuffix;
}
