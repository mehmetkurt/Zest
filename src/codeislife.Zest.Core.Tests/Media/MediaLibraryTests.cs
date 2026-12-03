using System.Text;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Modules.Media;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

public sealed class MediaLibraryTests
{
    [Fact]
    public async Task Media_feature_registers_library()
    {
        await using var provider = BuildProvider();
        Assert.NotNull(provider.GetService<IMediaLibrary>());
        Assert.NotNull(provider.GetService<IBlobStorage>());
    }

    [Fact]
    public async Task Upload_list_open_and_delete()
    {
        await using var provider = BuildProvider();
        var library = provider.GetRequiredService<IMediaLibrary>();

        await using var upload = new MemoryStream(Encoding.UTF8.GetBytes("hello-media"));
        var created = await library.UploadAsync(
            "banner.png",
            "image/png",
            upload,
            title: "Banner",
            altText: "Kampanya görseli");

        Assert.Equal("banner.png", created.FileName);
        Assert.Equal("image/png", created.ContentType);
        Assert.Equal("Banner", created.Title);
        Assert.Equal("Kampanya görseli", created.AltText);
        Assert.StartsWith("media/", created.BlobPath, StringComparison.Ordinal);
        Assert.Equal($"/admin/api/media/{created.Id}/content", created.ContentUrl);

        var listed = await library.ListAsync();
        Assert.Contains(listed, a => a.Id == created.Id);

        var fetched = await library.GetAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal(created.FileName, fetched!.FileName);

        await using var content = await library.OpenContentAsync(created.Id);
        Assert.NotNull(content);
        using var reader = new StreamReader(content!);
        Assert.Equal("hello-media", await reader.ReadToEndAsync());

        Assert.True(await library.DeleteAsync(created.Id));
        Assert.Null(await library.GetAsync(created.Id));
        Assert.Null(await library.OpenContentAsync(created.Id));
        Assert.False(await library.DeleteAsync(created.Id));
    }

    [Fact]
    public async Task MediaAsset_rejects_empty_file_name()
    {
        await using var provider = BuildProvider();
        var library = provider.GetRequiredService<IMediaLibrary>();
        await using var stream = new MemoryStream([1, 2, 3]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            library.UploadAsync("   ", "text/plain", stream));
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IBlobStorage, InMemoryBlobStorage>();
        new MediaFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
