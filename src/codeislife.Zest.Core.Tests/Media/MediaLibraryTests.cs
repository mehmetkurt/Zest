using System.Text;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Modules.Media;
using Microsoft.Extensions.DependencyInjection;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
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
        Assert.NotNull(provider.GetService<IMediaTransformPipeline>());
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
        // PassThrough pipeline — varyant yok
        Assert.Empty(created.Variants);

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
    public async Task Upload_image_generates_thumb_and_medium_variants()
    {
        await using var provider = BuildProvider(withImageSharp: true);
        var library = provider.GetRequiredService<IMediaLibrary>();
        var blobs = provider.GetRequiredService<IBlobStorage>();

        await using var upload = CreatePng(400, 300);
        var created = await library.UploadAsync("photo.png", "image/png", upload);

        Assert.Equal(2, created.Variants.Count);
        Assert.Contains(created.Variants, v => v.Name == MediaVariants.Thumb);
        Assert.Contains(created.Variants, v => v.Name == MediaVariants.Medium);
        Assert.Equal(
            $"/admin/api/media/{created.Id}/content?variant=thumb",
            created.ThumbUrl);
        Assert.All(created.Variants, v => Assert.Equal("image/jpeg", v.ContentType));

        await using var thumb = await library.OpenContentAsync(created.Id, MediaVariants.Thumb);
        Assert.NotNull(thumb);
        Assert.True(thumb!.Length > 0);

        await using var medium = await library.OpenContentAsync(created.Id, MediaVariants.Medium);
        Assert.NotNull(medium);

        Assert.True(await blobs.ExistsAsync(
            MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, ".jpg")));

        Assert.True(await library.DeleteAsync(created.Id));
        Assert.False(await blobs.ExistsAsync(
            MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, ".jpg")));
        Assert.Null(await library.OpenContentAsync(created.Id, MediaVariants.Thumb));
    }

    [Fact]
    public async Task Non_image_upload_skips_transform()
    {
        await using var provider = BuildProvider(withImageSharp: true);
        var library = provider.GetRequiredService<IMediaLibrary>();

        await using var upload = new MemoryStream(Encoding.UTF8.GetBytes("%PDF-1.4"));
        var created = await library.UploadAsync("doc.pdf", "application/pdf", upload);

        Assert.Empty(created.Variants);
        Assert.Equal(created.ContentUrl, created.ThumbUrl);
        Assert.Null(await library.OpenContentAsync(created.Id, MediaVariants.Thumb));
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

    [Fact]
    public void Media_manifest_is_0_3_0()
    {
        var feature = new MediaFeature();
        Assert.Equal("0.3.0", feature.Manifest.Version);
        Assert.Equal("Zest.Media", feature.Manifest.Id);
    }

    private static ServiceProvider BuildProvider(bool withImageSharp = false)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IBlobStorage, InMemoryBlobStorage>();
        if (withImageSharp)
            services.AddSingleton<IMediaTransformPipeline, ImageSharpMediaTransformPipeline>();
        new MediaFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }

    private static MemoryStream CreatePng(int width, int height)
    {
        using var image = new Image<Rgba32>(width, height);
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            image[x, y] = new Rgba32((byte)(x % 256), (byte)(y % 256), 80);

        var stream = new MemoryStream();
        image.SaveAsPng(stream);
        stream.Position = 0;
        return stream;
    }
}
