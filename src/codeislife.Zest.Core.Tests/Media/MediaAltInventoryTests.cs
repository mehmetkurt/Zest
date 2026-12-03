using codeislife.Zest.Core.Media;
using codeislife.Zest.Modules.Media.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

public sealed class MediaAltInventoryTests
{
    [Fact]
    public async Task ListMissingAlt_returns_only_images_without_alt()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.Configure<ZestMediaOptions>(_ => { });
        // MediaLibraryTests helper pattern — reuse feature registration via library fake
        var library = new FakeLibrary(
        [
            Doc("a.png", "image/png", alt: null),
            Doc("b.png", "image/png", alt: "Atölye"),
            Doc("c.pdf", "application/pdf", alt: null)
        ]);
        var inventory = new MediaAltInventory(library, Options.Create(new ZestMediaOptions()));

        var missing = await inventory.ListMissingAltAsync();
        Assert.Single(missing);
        Assert.Equal("a.png", missing[0].FileName);
    }

    [Fact]
    public async Task AdvisePublish_soft_when_missing_and_block_disabled()
    {
        var library = new FakeLibrary([Doc("a.png", "image/png", alt: null)]);
        var inventory = new MediaAltInventory(
            library,
            Options.Create(new ZestMediaOptions { BlockPublishOnMissingAlt = false }));

        var advice = await inventory.AdvisePublishAsync();
        Assert.Equal(1, advice.MissingCount);
        Assert.False(advice.ShouldBlock);
        Assert.Contains("soft", advice.Message!, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/admin/media?altMissing=1", advice.Message!, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AdvisePublish_blocks_when_option_enabled()
    {
        var library = new FakeLibrary([Doc("a.png", "image/png", alt: null)]);
        var inventory = new MediaAltInventory(
            library,
            Options.Create(new ZestMediaOptions { BlockPublishOnMissingAlt = true }));

        var advice = await inventory.AdvisePublishAsync();
        Assert.True(advice.ShouldBlock);
        Assert.Contains("engellendi", advice.Message!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AdvisePublish_ok_when_inventory_clean()
    {
        var library = new FakeLibrary([Doc("a.png", "image/png", alt: "Ok")]);
        var inventory = new MediaAltInventory(library, Options.Create(new ZestMediaOptions()));
        var advice = await inventory.AdvisePublishAsync();
        Assert.Equal(0, advice.MissingCount);
        Assert.False(advice.ShouldBlock);
        Assert.Null(advice.Message);
    }

    private static MediaAssetDocument Doc(string fileName, string contentType, string? alt) =>
        new()
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = 10,
            BlobPath = "blobs/" + fileName,
            AltText = alt,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

    private sealed class FakeLibrary(IReadOnlyList<MediaAssetDocument> items) : IMediaLibrary
    {
        public Task<IReadOnlyList<MediaAssetDocument>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(items);

        public Task<MediaAssetDocument?> GetAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(items.FirstOrDefault(i => i.Id == id));

        public Task<MediaAssetDocument> UploadAsync(
            string fileName,
            string contentType,
            Stream content,
            string? title = null,
            string? altText = null,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task<Stream?> OpenContentAsync(
            Guid id,
            string? variant = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(null);

        public Task<MediaAssetDocument?> RegenerateVariantsAsync(
            Guid id,
            bool force = false,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<MediaAssetDocument?>(null);
    }
}
