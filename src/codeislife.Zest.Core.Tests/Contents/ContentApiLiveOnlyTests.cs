using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Modules.Contents;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

/// <summary>Content API live-only — draft satırları sızmaz (Save ≠ Publish).</summary>
public sealed class ContentApiLiveOnlyTests
{
    [Fact]
    public async Task GetLiveBySlug_returns_null_until_publish()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();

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
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"t\":\"draft\"}" }]
                        }
                    ]
                }
            ]);

        Assert.Null(await publisher.GetLiveBySlugAsync("kampanya"));

        await publisher.PublishAsync(created.Id, "v1");

        var live = await publisher.GetLiveBySlugAsync("kampanya");
        Assert.NotNull(live);
        Assert.Equal(PagePublicationStatus.Published, live!.Status);
        Assert.Empty(live.DraftRows);
        Assert.NotNull(live.LiveRows);
        Assert.Equal("heading", live.LiveRows![0].Cells[0].Widgets[0].Type);
        Assert.Equal("{\"t\":\"draft\"}", live.LiveRows[0].Cells[0].Widgets[0].ConfigJson);
        Assert.False(live.HasUnpublishedChanges);
    }

    [Fact]
    public async Task GetLiveBySlug_ignores_unpublished_draft_edits()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();

        var created = await drafts.CreateAsync("Hakkımızda", "about");
        await drafts.SaveDraftAsync(
            created.Id,
            "Hakkımızda",
            "about",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "text", ConfigJson = "{\"v\":1}" }]
                        }
                    ]
                }
            ]);
        await publisher.PublishAsync(created.Id);

        await drafts.SaveDraftAsync(
            created.Id,
            "Hakkımızda",
            "about",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "text", ConfigJson = "{\"v\":2}" }]
                        }
                    ]
                }
            ]);

        var adminDraft = await drafts.GetDraftAsync(created.Id);
        var contentLive = await publisher.GetLiveBySlugAsync("about");

        Assert.True(adminDraft!.HasUnpublishedChanges);
        Assert.Equal("{\"v\":2}", adminDraft.DraftRows[0].Cells[0].Widgets[0].ConfigJson);
        Assert.Equal("{\"v\":1}", contentLive!.LiveRows![0].Cells[0].Widgets[0].ConfigJson);
        Assert.Empty(contentLive.DraftRows);
        Assert.False(contentLive.HasUnpublishedChanges);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        new ContentsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
