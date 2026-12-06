using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Widget / Studio config alanı türü (<c>zest.widget.json</c> fields.kind).
/// FE <c>WidgetFieldKind</c> ve JSON schema ile hizalı; camelCase serialize.
/// </summary>
[JsonConverter(typeof(ZestWidgetFieldKindJsonConverter))]
public enum ZestWidgetFieldKind
{
    Text = 0,
    Textarea = 1,
    Media = 2,
    Select = 3,
    Boolean = 4,
    Color = 5,
    Align = 6,
    Icon = 7,
    Number = 8,
    Url = 9,
    /// <summary>Catalog / page / media referansı (many2one ruhu; kolon üretimi yok).</summary>
    Relation = 10,
    /// <summary>Mevcut relation üzerinden noktalı alan yolu (Odoo related ruhu; model builder OUT).</summary>
    Related = 11,
    /// <summary>Tekrarlayan JSON listesi (slides, FAQ items).</summary>
    List = 12
}

/// <summary>camelCase string enum for widget field kinds.</summary>
public sealed class ZestWidgetFieldKindJsonConverter : JsonConverter<ZestWidgetFieldKind>
{
    private static readonly JsonConverter<ZestWidgetFieldKind> Inner =
        (JsonConverter<ZestWidgetFieldKind>)new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
            .CreateConverter(typeof(ZestWidgetFieldKind), JsonSerializerOptions.Default);

    public override ZestWidgetFieldKind Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Inner.Read(ref reader, typeToConvert, options)!;

    public override void Write(Utf8JsonWriter writer, ZestWidgetFieldKind value, JsonSerializerOptions options) =>
        Inner.Write(writer, value, options);
}
