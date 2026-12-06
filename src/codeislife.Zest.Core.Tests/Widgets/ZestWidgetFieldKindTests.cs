using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

public sealed class ZestWidgetFieldKindTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    [Theory]
    [InlineData("text", ZestWidgetFieldKind.Text)]
    [InlineData("select", ZestWidgetFieldKind.Select)]
    [InlineData("boolean", ZestWidgetFieldKind.Boolean)]
    [InlineData("relation", ZestWidgetFieldKind.Relation)]
    [InlineData("related", ZestWidgetFieldKind.Related)]
    [InlineData("list", ZestWidgetFieldKind.List)]
    [InlineData("align", ZestWidgetFieldKind.Align)]
    [InlineData("icon", ZestWidgetFieldKind.Icon)]
    [InlineData("color", ZestWidgetFieldKind.Color)]
    [InlineData("number", ZestWidgetFieldKind.Number)]
    [InlineData("url", ZestWidgetFieldKind.Url)]
    public void Manifest_field_kind_roundtrips(string jsonKind, ZestWidgetFieldKind expected)
    {
        var json = $$"""
            {
              "id": "sample",
              "version": "0.1.0",
              "label": "Sample",
              "defaultConfig": {},
              "fields": [
                { "key": "x", "label": "X", "kind": "{{jsonKind}}" }
              ]
            }
            """;

        var manifest = ZestWidgetManifestLoader.Parse(json);
        Assert.Equal(expected, manifest.Fields[0].Kind);

        var serialized = JsonSerializer.Serialize(manifest.Fields[0].Kind, Options);
        Assert.Equal($"\"{jsonKind}\"", serialized);
    }

    [Fact]
    public void Unknown_kind_throws_on_parse()
    {
        var json = """
            {
              "id": "sample",
              "version": "0.1.0",
              "label": "Sample",
              "defaultConfig": {},
              "fields": [
                { "key": "x", "label": "X", "kind": "not-a-real-kind" }
              ]
            }
            """;

        Assert.ThrowsAny<JsonException>(() => ZestWidgetManifestLoader.Parse(json));
    }
}
