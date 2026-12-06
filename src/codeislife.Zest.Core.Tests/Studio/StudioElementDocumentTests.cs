using System.Text.Json;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class StudioElementDocumentTests
{
    [Fact]
    public void Structure_properties_cover_row_cell_area()
    {
        Assert.Contains(StudioStructureProperties.ForRow(), p => p.Key == "gap");
        Assert.Contains(StudioStructureProperties.ForCell(), p => p.Key == "span");
        Assert.Contains(
            StudioStructureProperties.ForArea(ZestWidgetPlacement.AreaContent),
            p => p.Key == "area");
    }

    [Fact]
    public void Element_document_serializes_camel_case_kind()
    {
        var doc = new StudioElementDocument
        {
            Kind = StudioElementKind.Widget,
            Id = "w1",
            Type = "faq",
            Path = "content/rows[0]/cells[0]/widgets[0]",
            Label = "SSS",
            Properties =
            [
                new StudioPropertyFieldDocument
                {
                    Key = "items",
                    Label = "Items",
                    Kind = ZestWidgetFieldKind.List
                }
            ]
        };

        var json = JsonSerializer.Serialize(doc, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        Assert.Contains("\"kind\":\"widget\"", json, StringComparison.Ordinal);
        Assert.Contains("\"path\"", json, StringComparison.Ordinal);
        Assert.Contains("\"properties\"", json, StringComparison.Ordinal);
    }
}
