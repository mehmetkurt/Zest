using codeislife.Zest.Core.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>Proje galeri JSON — CT + project-gallery hizası.</summary>
public sealed class ProjectGalleryJsonTests
{
    [Fact]
    public void Parse_maps_project_gallery_shape()
    {
        var items = ProjectGalleryJson.Parse(
            """[{"title":"A","caption":"C","imageSrc":"/a.jpg","imageAlt":"Alt","href":"/projeler/a"}]""");
        Assert.Single(items);
        Assert.Equal("A", items[0].Title);
        Assert.Equal("C", items[0].Caption);
        Assert.Equal("/a.jpg", items[0].ImageSrc);
        Assert.Equal("Alt", items[0].ImageAlt);
        Assert.Equal("/projeler/a", items[0].Href);
    }

    [Fact]
    public void Parse_accepts_src_alt_aliases()
    {
        var items = ProjectGalleryJson.Parse("""[{"title":"X","src":"/x.jpg","alt":"Xa"}]""");
        Assert.Equal("/x.jpg", items[0].ImageSrc);
        Assert.Equal("Xa", items[0].ImageAlt);
    }

    [Fact]
    public void Parse_invalid_returns_empty()
    {
        Assert.Empty(ProjectGalleryJson.Parse("{not-json"));
        Assert.Empty(ProjectGalleryJson.Parse(null));
    }
}
