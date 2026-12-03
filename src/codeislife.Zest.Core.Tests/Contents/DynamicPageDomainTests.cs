using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Domain.Contents;
using Xunit;

namespace codeislife.Zest.Core.Tests.Contents;

public sealed class DynamicPageDomainTests
{
    [Fact]
    public void Create_starts_as_draft_without_live()
    {
        var page = DynamicPage.Create("Ana Sayfa", "home");

        Assert.Equal(PagePublicationStatus.Draft, page.Status);
        Assert.Null(page.Live);
        Assert.False(page.HasUnpublishedChanges);
        Assert.Equal(0, page.LatestRevisionNumber);
        Assert.Equal("home", page.Slug);
    }

    [Fact]
    public void SaveDraft_does_not_publish()
    {
        var page = DynamicPage.Create("Home");
        var canvas = SampleCanvas("hero");

        page.SaveDraft("Home", "home", canvas);

        Assert.Equal(PagePublicationStatus.Draft, page.Status);
        Assert.Null(page.Live);
        Assert.Single(page.Draft.Rows);
        Assert.Equal("hero", page.Draft.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Empty(page.Revisions);
    }

    [Fact]
    public void Publish_promotes_draft_to_live_and_creates_revision()
    {
        var page = DynamicPage.Create("Home", "home");
        page.SaveDraft("Home", "home", SampleCanvas("hero"));

        var revision = page.Publish("ilk yayın");

        Assert.Equal(PagePublicationStatus.Published, page.Status);
        Assert.NotNull(page.Live);
        Assert.Equal("hero", page.Live!.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal(1, page.LatestRevisionNumber);
        Assert.Equal(1, revision.Number);
        Assert.Equal("ilk yayın", revision.Note);
        Assert.False(page.HasUnpublishedChanges);
    }

    [Fact]
    public void SaveDraft_after_publish_marks_unpublished_changes_without_touching_live()
    {
        var page = DynamicPage.Create("Home", "home");
        page.SaveDraft("Home", "home", SampleCanvas("hero"));
        page.Publish();

        page.SaveDraft("Home", "home", SampleCanvas("cta"));

        Assert.Equal(PagePublicationStatus.Published, page.Status);
        Assert.True(page.HasUnpublishedChanges);
        Assert.Equal("hero", page.Live!.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal("cta", page.Draft.Rows[0].Cells[0].Widgets[0].Type);
    }

    [Fact]
    public void Unpublish_clears_live_keeps_draft()
    {
        var page = DynamicPage.Create("Home", "home");
        page.SaveDraft("Home", "home", SampleCanvas("hero"));
        page.Publish();

        page.Unpublish();

        Assert.Equal(PagePublicationStatus.Draft, page.Status);
        Assert.Null(page.Live);
        Assert.Equal("hero", page.Draft.Rows[0].Cells[0].Widgets[0].Type);
    }

    [Fact]
    public void RestoreRevision_loads_snapshot_into_draft_without_publish()
    {
        var page = DynamicPage.Create("Home", "home");
        page.SaveDraft("Home", "home", SampleCanvas("hero"));
        var published = page.Publish("v1");

        page.SaveDraft("Home", "home", SampleCanvas("cta"));
        Assert.True(page.HasUnpublishedChanges);

        page.RestoreRevision(published.Id);

        Assert.Equal(PagePublicationStatus.Published, page.Status);
        Assert.Equal("hero", page.Draft.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal("hero", page.Live!.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal(1, page.LatestRevisionNumber);
        Assert.Single(page.Revisions);
        Assert.True(page.HasUnpublishedChanges);
    }

    [Fact]
    public void Archive_blocks_further_save_and_publish()
    {
        var page = DynamicPage.Create("Home", "home");
        page.Archive();

        Assert.Throws<InvalidOperationException>(() =>
            page.SaveDraft("Home", "home", SampleCanvas("x")));
        Assert.Throws<InvalidOperationException>(() => page.Publish());
        Assert.Throws<InvalidOperationException>(() =>
            page.RestoreRevision(Guid.NewGuid()));
    }

    [Fact]
    public void Nested_rows_are_cloned_on_publish()
    {
        var page = DynamicPage.Create("Nested", "nested");
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 6 };
        var widget = new PageWidget { Type = "section" };
        widget.NestedRows.Add(new PageRow
        {
            Cells =
            {
                new PageCell
                {
                    Span = 12,
                    Widgets = { new PageWidget { Type = "text", ConfigJson = "{\"t\":\"hi\"}" } }
                }
            }
        });
        cell.Widgets.Add(widget);
        row.Cells.Add(cell);
        canvas.Rows.Add(row);

        page.SaveDraft("Nested", "nested", canvas);
        page.Publish();

        page.Draft.Rows[0].Cells[0].Widgets[0].NestedRows[0].Cells[0].Widgets[0].ConfigJson =
            "{\"t\":\"changed\"}";

        Assert.Equal(
            "{\"t\":\"hi\"}",
            page.Live!.Rows[0].Cells[0].Widgets[0].NestedRows[0].Cells[0].Widgets[0].ConfigJson);
    }

    private static PageCanvas SampleCanvas(string widgetType)
    {
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget { Type = widgetType });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        return canvas;
    }
}
