using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>Widget config alanı türü (<c>zest.widget.json</c> fields.kind).</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ZestWidgetFieldKind
{
    Text = 0,
    Textarea = 1,
    Media = 2
}
