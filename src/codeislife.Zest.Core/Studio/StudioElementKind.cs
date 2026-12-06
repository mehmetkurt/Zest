using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Studio;

/// <summary>Studio düzen düğümü türü (layout Area / canvas Row·Cell·Widget). FE: area|row|cell|widget.</summary>
[JsonConverter(typeof(StudioElementKindJsonConverter))]
public enum StudioElementKind
{
    Area = 0,
    Row = 1,
    Cell = 2,
    Widget = 3
}

/// <summary>camelCase string enum converter.</summary>
public sealed class StudioElementKindJsonConverter : JsonConverter<StudioElementKind>
{
    private static readonly JsonConverter<StudioElementKind> Inner =
        (JsonConverter<StudioElementKind>)new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
            .CreateConverter(typeof(StudioElementKind), JsonSerializerOptions.Default);

    public override StudioElementKind Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Inner.Read(ref reader, typeToConvert, options)!;

    public override void Write(Utf8JsonWriter writer, StudioElementKind value, JsonSerializerOptions options) =>
        Inner.Write(writer, value, options);
}
