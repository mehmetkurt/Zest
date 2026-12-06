using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class StudioStructurePropertiesTests
{
    [Fact]
    public void ForCell_includes_span_number()
    {
        var fields = StudioStructureProperties.ForCell();
        Assert.Contains(fields, f => f.Key == "span" && f.Kind == ZestWidgetFieldKind.Number);
        Assert.Contains(fields, f => f.Key == "align" && f.Kind == ZestWidgetFieldKind.Align);
    }

    [Fact]
    public void ForRow_includes_visibility()
    {
        var fields = StudioStructureProperties.ForRow();
        Assert.Contains(fields, f => f.Key == "visibility");
    }

    [Fact]
    public void ForRow_includes_style_chrome_fields()
    {
        var fields = StudioStructureProperties.ForRow();
        Assert.Contains(fields, f => f.Key == "background" && f.Kind == ZestWidgetFieldKind.Color);
        Assert.Contains(fields, f => f.Key == "padding" && f.Kind == ZestWidgetFieldKind.Select);
        Assert.Contains(fields, f => f.Key == "align" && f.Kind == ZestWidgetFieldKind.Align);
    }
}
