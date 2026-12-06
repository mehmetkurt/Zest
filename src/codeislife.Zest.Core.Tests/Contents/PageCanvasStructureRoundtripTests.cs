using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

/// <summary>
/// Studio satır stil token’ları SaveDraft → domain → document round-trip
/// (eski mapper Id/Cells dışında Gap/Background/… düşürüyordu → Public’te etkisiz).
/// </summary>
public sealed class PageCanvasStructureRoundtripTests
{
    [Fact]
    public async Task SaveDraft_preserves_row_and_cell_structure_styles()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();
        var canvas = provider.GetRequiredService<ICanvasHtmlRenderer>();

        var created = await drafts.CreateAsync("Stil Sayfa", "stil-sayfa");
        await drafts.SaveDraftAsync(
            created.Id,
            "Stil Sayfa",
            "stil-sayfa",
            [
                new CanvasRow
                {
                    Id = "row-styled",
                    Gap = "lg",
                    Padding = "sm",
                    Align = "center",
                    Background = "#102a43",
                    Visibility = "visible",
                    Cells =
                    [
                        new CanvasCell
                        {
                            Id = "cell-a",
                            Span = 6,
                            Align = "right",
                            Widgets =
                            [
                                new CanvasWidget
                                {
                                    Type = "heading",
                                    ConfigJson = "{\"text\":\"Studio stil\"}"
                                }
                            ]
                        }
                    ]
                }
            ]);

        var draft = await drafts.GetDraftAsync(created.Id);
        Assert.NotNull(draft);
        var row = draft!.DraftRows[0];
        Assert.Equal("lg", row.Gap);
        Assert.Equal("sm", row.Padding);
        Assert.Equal("center", row.Align);
        Assert.Equal("#102a43", row.Background);
        Assert.Equal("visible", row.Visibility);
        Assert.Equal("right", row.Cells[0].Align);

        await publisher.PublishAsync(created.Id, "stil-live");
        var live = await publisher.GetLiveBySlugAsync("stil-sayfa");
        Assert.NotNull(live);
        var liveRow = live!.LiveRows![0];
        Assert.Equal("#102a43", liveRow.Background);
        Assert.Equal("lg", liveRow.Gap);

        var html = canvas.RenderBody(live.LiveRows!);
        Assert.Contains("data-row-gap=\"lg\"", html, StringComparison.Ordinal);
        Assert.Contains("data-row-padding=\"sm\"", html, StringComparison.Ordinal);
        Assert.Contains("data-row-align=\"center\"", html, StringComparison.Ordinal);
        Assert.Contains("background:#102a43", html, StringComparison.Ordinal);
        Assert.Contains("data-cell-align=\"right\"", html, StringComparison.Ordinal);
        Assert.Contains(">Studio stil</h1>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SaveDraft_rejects_unsafe_background_css()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();

        var created = await drafts.CreateAsync("XSS", "xss-bg");
        await drafts.SaveDraftAsync(
            created.Id,
            "XSS",
            "xss-bg",
            [
                new CanvasRow
                {
                    Background = "red;}\"></div><script>alert(1)</script>",
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"x\"}" }]
                        }
                    ]
                }
            ]);

        var draft = await drafts.GetDraftAsync(created.Id);
        Assert.Null(draft!.DraftRows[0].Background);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        new ContentsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
