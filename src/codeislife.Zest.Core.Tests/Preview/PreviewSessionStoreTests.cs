using codeislife.Zest.Core.Canvas;
using Xunit;

namespace codeislife.Zest.Core.Tests.Preview;

public sealed class PreviewSessionStoreTests
{
    [Fact]
    public void Set_Then_TryGet_ReturnsLatestSnapshot()
    {
        var store = new InMemoryPreviewSessionStore();
        var snapshot = new PreviewDraftSnapshot
        {
            DraftToken = "abc123",
            PageId = "demo",
            Rows =
            [
                new CanvasRow
                {
                    Id = "row1",
                    Cells =
                    [
                        new CanvasCell
                        {
                            Id = "cell1",
                            Span = 12,
                            Widgets =
                            [
                                new CanvasWidget { Id = "w1", Type = "heading", ConfigJson = """{"text":"Merhaba"}""" }
                            ]
                        }
                    ]
                }
            ],
            UpdatedAtUtc = DateTimeOffset.Parse("2026-12-03T13:00:00Z")
        };

        store.Set(snapshot);

        Assert.True(store.TryGet("abc123", out var found));
        Assert.NotNull(found);
        Assert.Equal("demo", found!.PageId);
        Assert.Single(found.Rows);
        Assert.Equal("heading", found.Rows[0].Cells[0].Widgets[0].Type);
    }

    [Fact]
    public void Remove_DropsSnapshot()
    {
        var store = new InMemoryPreviewSessionStore();
        store.Set(new PreviewDraftSnapshot
        {
            DraftToken = "t1",
            PageId = "p1",
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        store.Remove("t1");

        Assert.False(store.TryGet("t1", out _));
    }

    [Fact]
    public void GroupName_UsesPreviewPrefix()
    {
        Assert.Equal("preview:tok", PreviewHubGroups.ForToken("tok"));
    }

    [Fact]
    public void DraftToken_IsStableForSamePageId()
    {
        var a = PreviewDraftTokens.FromPageId("demo");
        var b = PreviewDraftTokens.FromPageId("demo");
        Assert.Equal(a, b);
        Assert.Equal(16, a.Length);
        Assert.NotEqual(a, PreviewDraftTokens.FromPageId("other"));
    }
}
