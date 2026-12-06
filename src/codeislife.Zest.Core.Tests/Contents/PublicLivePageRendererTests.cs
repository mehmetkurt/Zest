using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

/// <summary>Public live page → tema zone HTML; draft sızmaz.</summary>
public sealed class PublicLivePageRendererTests
{
    [Fact]
    public void Canvas_html_renders_builtin_heading_text_image()
    {
        using var provider = BuildProvider();
        var canvas = provider.GetRequiredService<ICanvasHtmlRenderer>();

        var html = canvas.RenderBody(
        [
            new CanvasRow
            {
                Id = "r1",
                Cells =
                [
                    new CanvasCell
                    {
                        Id = "c1",
                        Span = 12,
                        Widgets =
                        [
                            new CanvasWidget { Id = "w1", Type = "heading", ConfigJson = "{\"text\":\"Merhaba\"}" },
                            new CanvasWidget { Id = "w2", Type = "text", ConfigJson = "{\"text\":\"Gövde\"}" },
                            new CanvasWidget { Id = "w3", Type = "image", ConfigJson = "{\"src\":\"/m.png\",\"alt\":\"Logo\"}" }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-canvas=\"live\"", html, StringComparison.Ordinal);
        Assert.Contains("data-widget-type=\"heading\"", html, StringComparison.Ordinal);
        Assert.Contains(">Merhaba</h1>", html, StringComparison.Ordinal);
        Assert.Contains(">Gövde</p>", html, StringComparison.Ordinal);
        Assert.Contains("src=\"/m.png\"", html, StringComparison.Ordinal);
        Assert.Contains("alt=\"Logo\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_emits_row_structure_styles()
    {
        using var provider = BuildProvider();
        var canvas = provider.GetRequiredService<ICanvasHtmlRenderer>();

        var html = canvas.RenderBody(
        [
            new CanvasRow
            {
                Id = "r-style",
                Gap = "sm",
                Padding = "lg",
                Align = "center",
                Background = "#0f172a",
                Visibility = "hidden",
                Cells =
                [
                    new CanvasCell
                    {
                        Span = 4,
                        Align = "left",
                        Widgets =
                        [
                            new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"Gizli\"}" }
                        ]
                    }
                ]
            }
        ]);

        Assert.Contains("data-row-gap=\"sm\"", html, StringComparison.Ordinal);
        Assert.Contains("data-row-padding=\"lg\"", html, StringComparison.Ordinal);
        Assert.Contains("data-row-align=\"center\"", html, StringComparison.Ordinal);
        Assert.Contains("data-row-visibility=\"hidden\"", html, StringComparison.Ordinal);
        Assert.Contains("background:#0f172a", html, StringComparison.Ordinal);
        Assert.Contains("padding-block:2.5rem", html, StringComparison.Ordinal);
        Assert.Contains("data-cell-align=\"left\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Canvas_html_encodes_config_text()
    {
        using var provider = BuildProvider();
        var canvas = provider.GetRequiredService<ICanvasHtmlRenderer>();

        var html = canvas.RenderBody(
        [
            new CanvasRow
            {
                Cells =
                [
                    new CanvasCell
                    {
                        Widgets =
                        [
                            new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"<script>x</script>\"}" }
                        ]
                    }
                ]
            }
        ]);

        Assert.DoesNotContain("<script>x</script>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;x&lt;/script&gt;", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Public_renderer_places_live_rows_in_content_zone_not_draft()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();
        var theme = provider.GetRequiredService<IZestTheme>();
        var renderer = provider.GetRequiredService<IPublicLivePageRenderer>();

        var created = await drafts.CreateAsync("Kampanya", "kampanya");
        await drafts.SaveDraftAsync(
            created.Id,
            "Kampanya",
            "kampanya",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"LIVE\"}" }]
                        }
                    ]
                }
            ]);
        await publisher.PublishAsync(created.Id);

        await drafts.SaveDraftAsync(
            created.Id,
            "Kampanya",
            "kampanya",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"DRAFT-ONLY\"}" }]
                        }
                    ]
                }
            ]);

        var live = await publisher.GetLiveBySlugAsync("kampanya");
        Assert.NotNull(live);

        var html = await renderer.RenderAsync(live!, theme);

        Assert.Contains("data-zone-id=\"Header\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Content\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Footer\"", html, StringComparison.Ordinal);
        Assert.Contains("data-page-slug=\"kampanya\"", html, StringComparison.Ordinal);
        Assert.Contains("data-canvas=\"live\"", html, StringComparison.Ordinal);
        Assert.Contains(">LIVE</h1>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("DRAFT-ONLY", html, StringComparison.Ordinal);
        Assert.Contains("<title>Kampanya — Zest</title>", html, StringComparison.Ordinal);
        Assert.Contains("/_content/codeislife.Zest.Theme.Default/public/css/theme.css", html, StringComparison.Ordinal);
        Assert.Empty(live!.DraftRows);
    }

    [Fact]
    public async Task Public_renderer_rejects_non_published_document()
    {
        await using var provider = BuildProvider();
        var theme = provider.GetRequiredService<IZestTheme>();
        var renderer = provider.GetRequiredService<IPublicLivePageRenderer>();

        var draftOnly = new DynamicPageDocument
        {
            Id = Guid.NewGuid(),
            Title = "Taslak",
            Slug = "taslak",
            Status = PagePublicationStatus.Draft,
            LiveRows = null
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => renderer.RenderAsync(draftOnly, theme));
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        new ContentsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
