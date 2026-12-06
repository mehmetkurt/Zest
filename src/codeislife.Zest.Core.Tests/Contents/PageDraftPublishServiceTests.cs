using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

public sealed class PageDraftPublishServiceTests
{
    [Fact]
    public async Task Contents_feature_registers_draft_and_publish_services()
    {
        var services = new ServiceCollection();
        var feature = new ContentsFeature();
        feature.ConfigureServices(services);
        await using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetService<IPageDraftEditor>());
        Assert.NotNull(provider.GetService<IPagePublisher>());
    }

    [Fact]
    public async Task Save_does_not_expose_live_until_publish()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();

        var created = await drafts.CreateAsync("Kampanya", "kampanya");
        var rows = new List<CanvasRow>
        {
            new()
            {
                Cells =
                [
                    new CanvasCell
                    {
                        Span = 12,
                        Widgets = [new CanvasWidget { Type = "banner", ConfigJson = "{\"v\":1}" }]
                    }
                ]
            }
        };

        var saved = await drafts.SaveDraftAsync(created.Id, "Kampanya", "kampanya", rows);
        var liveBefore = await publisher.GetLiveAsync(created.Id);

        Assert.Equal(PagePublicationStatus.Draft, saved.Status);
        Assert.Null(liveBefore);
        Assert.Null(saved.LiveRows);

        var revision = await publisher.PublishAsync(created.Id, "go-live");
        var liveAfter = await publisher.GetLiveAsync(created.Id);
        var draftAfter = await drafts.GetDraftAsync(created.Id);

        Assert.Equal(1, revision.Number);
        Assert.NotNull(liveAfter);
        Assert.Equal(PagePublicationStatus.Published, liveAfter!.Status);
        Assert.Equal("banner", liveAfter.LiveRows![0].Cells[0].Widgets[0].Type);
        Assert.False(draftAfter!.HasUnpublishedChanges);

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
                            Widgets = [new CanvasWidget { Type = "banner", ConfigJson = "{\"v\":2}" }]
                        }
                    ]
                }
            ]);

        var draftDirty = await drafts.GetDraftAsync(created.Id);
        var liveStill = await publisher.GetLiveAsync(created.Id);

        Assert.True(draftDirty!.HasUnpublishedChanges);
        Assert.Equal("{\"v\":1}", liveStill!.LiveRows![0].Cells[0].Widgets[0].ConfigJson);
        Assert.Equal("{\"v\":2}", draftDirty.DraftRows[0].Cells[0].Widgets[0].ConfigJson);
    }

    [Fact]
    public async Task GetDraftBySlug_returns_seeded_or_created_page()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();

        var created = await drafts.CreateAsync("SlugLook", "slug-look");
        var bySlug = await drafts.GetDraftBySlugAsync("slug-look");
        var missing = await drafts.GetDraftBySlugAsync("yok-slug");

        Assert.NotNull(bySlug);
        Assert.Equal(created.Id, bySlug!.Id);
        Assert.Null(missing);
    }

    [Fact]
    public async Task List_and_restore_revision_does_not_publish()
    {
        await using var provider = BuildProvider();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();

        var created = await drafts.CreateAsync("Rev", "rev");
        await drafts.SaveDraftAsync(
            created.Id,
            "Rev",
            "rev",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Span = 12,
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"t\":\"a\"}" }]
                        }
                    ]
                }
            ]);

        var first = await publisher.PublishAsync(created.Id, "v1");
        await drafts.SaveDraftAsync(
            created.Id,
            "Rev",
            "rev",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"t\":\"b\"}" }]
                        }
                    ]
                }
            ]);
        await publisher.PublishAsync(created.Id, "v2");

        await drafts.SaveDraftAsync(
            created.Id,
            "Rev",
            "rev",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"t\":\"c\"}" }]
                        }
                    ]
                }
            ]);

        var revisions = await drafts.ListRevisionsAsync(created.Id);
        Assert.Equal(2, revisions.Count);
        Assert.Equal(2, revisions[0].Number);
        Assert.Equal(1, revisions[1].Number);

        var restored = await drafts.RestoreRevisionAsync(created.Id, first.Id);
        var live = await publisher.GetLiveAsync(created.Id);

        Assert.Equal("{\"t\":\"a\"}", restored.DraftRows[0].Cells[0].Widgets[0].ConfigJson);
        Assert.Equal("{\"t\":\"b\"}", live!.LiveRows![0].Cells[0].Widgets[0].ConfigJson);
        Assert.Equal(PagePublicationStatus.Published, live.Status);
        Assert.True(restored.HasUnpublishedChanges);
        Assert.Equal(2, restored.LatestRevisionNumber);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        new ContentsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
