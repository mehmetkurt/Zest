using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class StudioDropPolicyTests
{
    private readonly StudioDropPolicy _policy = new();

    [Fact]
    public void CanDrop_respects_allowInAreas()
    {
        var manifest = new ZestWidgetManifest
        {
            Id = "hero-slideshow",
            Version = "0.1.0",
            Label = "Hero",
            AllowInAreas = ["content"]
        };

        Assert.True(_policy.CanDrop(manifest, "content", null));
        Assert.False(_policy.CanDrop(manifest, "header", null));
    }

    [Fact]
    public void CanDrop_respects_allowedParents_cell_root()
    {
        var manifest = new ZestWidgetManifest
        {
            Id = "heading",
            Version = "0.1.0",
            Label = "Heading",
            AllowedParents = []
        };

        Assert.True(_policy.CanDrop(manifest, "content", null));
        Assert.False(_policy.CanDrop(manifest, "content", "callout"));
    }
}
