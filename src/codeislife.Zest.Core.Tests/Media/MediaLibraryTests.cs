using System.Text;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Modules.Media;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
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
    public async Task Upload_image_generates_webp_thumb_and_medium_variants()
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
        Assert.All(created.Variants, v => Assert.Equal(MediaVariants.DeliveryContentType, v.ContentType));
        Assert.All(created.Variants, v => Assert.EndsWith(MediaVariants.DeliveryExtension, v.BlobPath));

        await using var thumb = await library.OpenContentAsync(created.Id, MediaVariants.Thumb);
        Assert.NotNull(thumb);
        Assert.True(thumb!.Length > 0);
        AssertWebp(thumb);

        await using var medium = await library.OpenContentAsync(created.Id, MediaVariants.Medium);
        Assert.NotNull(medium);
        AssertWebp(medium!);

        Assert.True(await blobs.ExistsAsync(
            MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, MediaVariants.DeliveryExtension)));

        Assert.True(await library.DeleteAsync(created.Id));
        Assert.False(await blobs.ExistsAsync(
            MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, MediaVariants.DeliveryExtension)));
        Assert.Null(await library.OpenContentAsync(created.Id, MediaVariants.Thumb));
    }

    [Fact]
    public async Task Regenerate_force_rewrites_webp_variants()
    {
        await using var provider = BuildProvider(withImageSharp: true);
        var library = provider.GetRequiredService<IMediaLibrary>();
        var blobs = provider.GetRequiredService<IBlobStorage>();

        await using var upload = CreatePng(320, 240);
        var created = await library.UploadAsync("shot.png", "image/png", upload);
        var thumbPath = MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, MediaVariants.DeliveryExtension);

        await using var marker = new MemoryStream([1, 2, 3, 4]);
        await blobs.WriteAsync(thumbPath, marker);
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, await ReadAllBytesAsync(blobs, thumbPath));

        var regenerated = await library.RegenerateVariantsAsync(created.Id, force: true);
        Assert.NotNull(regenerated);
        Assert.Equal(2, regenerated!.Variants.Count);
        Assert.All(regenerated.Variants, v => Assert.Equal(MediaVariants.DeliveryContentType, v.ContentType));

        var after = await ReadAllBytesAsync(blobs, thumbPath);
        Assert.NotEqual(new byte[] { 1, 2, 3, 4 }, after);
        Assert.True(after.Length > 4);
        AssertWebp(new MemoryStream(after));
    }

    [Fact]
    public async Task OpenContent_ondemand_regenerates_missing_webp_variant()
    {
        await using var provider = BuildProvider(withImageSharp: true);
        var library = provider.GetRequiredService<IMediaLibrary>();
        var blobs = provider.GetRequiredService<IBlobStorage>();

        await using var upload = CreatePng(200, 200);
        var created = await library.UploadAsync("lazy.png", "image/png", upload);

        var thumbPath = MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, MediaVariants.DeliveryExtension);
        var mediumPath = MediaBlobPaths.VariantPath(created.Id, MediaVariants.Medium, MediaVariants.DeliveryExtension);
        await blobs.DeleteAsync(thumbPath);
        await blobs.DeleteAsync(mediumPath);
        Assert.False(await blobs.ExistsAsync(thumbPath));

        await using var thumb = await library.OpenContentAsync(created.Id, MediaVariants.Thumb);
        Assert.NotNull(thumb);
        Assert.True(thumb!.Length > 0);
        AssertWebp(thumb);
        Assert.True(await blobs.ExistsAsync(thumbPath));
        Assert.True(await blobs.ExistsAsync(mediumPath));
    }

    [Fact]
    public async Task Regenerate_without_force_only_fills_missing()
    {
        await using var provider = BuildProvider(withImageSharp: true);
        var library = provider.GetRequiredService<IMediaLibrary>();
        var blobs = provider.GetRequiredService<IBlobStorage>();

        await using var upload = CreatePng(180, 120);
        var created = await library.UploadAsync("partial.png", "image/png", upload);
        var thumbPath = MediaBlobPaths.VariantPath(created.Id, MediaVariants.Thumb, MediaVariants.DeliveryExtension);
        var mediumPath = MediaBlobPaths.VariantPath(created.Id, MediaVariants.Medium, MediaVariants.DeliveryExtension);
        var thumbBefore = await ReadAllBytesAsync(blobs, thumbPath);

        await blobs.DeleteAsync(mediumPath);
        var doc = await library.RegenerateVariantsAsync(created.Id, force: false);
        Assert.NotNull(doc);
        Assert.Contains(doc!.Variants, v => v.Name == MediaVariants.Medium);
        Assert.True(await blobs.ExistsAsync(mediumPath));

        var thumbAfter = await ReadAllBytesAsync(blobs, thumbPath);
        Assert.Equal(thumbBefore, thumbAfter);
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

        var regen = await library.RegenerateVariantsAsync(created.Id, force: true);
        Assert.NotNull(regen);
        Assert.Empty(regen!.Variants);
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
    public async Task Upload_image_without_alt_soft_by_default()
    {
        await using var provider = BuildProvider();
        var library = provider.GetRequiredService<IMediaLibrary>();
        await using var upload = new MemoryStream(Encoding.UTF8.GetBytes("soft-alt"));
        var created = await library.UploadAsync("soft.png", "image/png", upload);
        Assert.True(created.AltMissing);
        Assert.Contains(MediaAltRules.MissingAltWarningCode,
            MediaAltRules.CollectUploadWarnings(created.ContentType, created.AltText));
    }

    [Fact]
    public async Task Upload_image_without_alt_hard_rejects_when_RequireAlt()
    {
        await using var provider = BuildProvider(requireAlt: true);
        var library = provider.GetRequiredService<IMediaLibrary>();
        await using var upload = new MemoryStream(Encoding.UTF8.GetBytes("hard-alt"));

        await Assert.ThrowsAsync<MediaAltRequiredException>(() =>
            library.UploadAsync("hard.png", "image/png", upload, altText: null));

        await using var ok = new MemoryStream(Encoding.UTF8.GetBytes("ok-alt"));
        var created = await library.UploadAsync(
            "ok.png", "image/png", ok, altText: "Atölye görseli");
        Assert.False(created.AltMissing);

        await using var pdf = new MemoryStream(Encoding.UTF8.GetBytes("%PDF"));
        var doc = await library.UploadAsync("skip.pdf", "application/pdf", pdf);
        Assert.False(doc.AltMissing);
    }

    [Fact]
    public void Media_manifest_is_0_5_0()
    {
        var feature = new MediaFeature();
        Assert.Equal("0.5.0", feature.Manifest.Version);
        Assert.Equal("Zest.Media", feature.Manifest.Id);
    }

    private static ServiceProvider BuildProvider(bool withImageSharp = false, bool requireAlt = false)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IBlobStorage, InMemoryBlobStorage>();
        services.Configure<ZestMediaOptions>(o => o.RequireAlt = requireAlt);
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

    private static async Task<byte[]> ReadAllBytesAsync(IBlobStorage blobs, string path)
    {
        await using var stream = await blobs.OpenReadAsync(path);
        Assert.NotNull(stream);
        using var ms = new MemoryStream();
        await stream!.CopyToAsync(ms);
        return ms.ToArray();
    }

    private static void AssertWebp(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
        using var image = Image.Load(stream);
        Assert.True(image.Width > 0);
        // Round-trip as WebP to confirm decode path accepted the bytes.
        using var probe = new MemoryStream();
        image.Save(probe, new WebpEncoder { Quality = 80 });
        Assert.True(probe.Length > 0);
        if (stream.CanSeek)
            stream.Position = 0;
    }
}
