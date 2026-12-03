using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Modules.Media.Mapping;

namespace codeislife.Zest.Modules.Media.Services;

/// <summary>Medya kütüphanesi — metadata + blob + transform varyant pipeline.</summary>
public sealed class MediaLibrary(
    IMediaAssetRepository repository,
    IBlobStorage blobs,
    IMediaTransformPipeline transform) : IMediaLibrary
{
    public async Task<IReadOnlyList<MediaAssetDocument>> ListAsync(CancellationToken cancellationToken = default)
    {
        var assets = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        var documents = new List<MediaAssetDocument>(assets.Count);
        foreach (var asset in assets)
            documents.Add(await ToDocumentAsync(asset, cancellationToken).ConfigureAwait(false));
        return documents;
    }

    public async Task<MediaAssetDocument?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return asset is null ? null : await ToDocumentAsync(asset, cancellationToken).ConfigureAwait(false);
    }

    public async Task<MediaAssetDocument> UploadAsync(
        string fileName,
        string contentType,
        Stream content,
        string? title = null,
        string? altText = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentNullException.ThrowIfNull(content);

        await using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);

        var asset = MediaAsset.Create(
            fileName: fileName,
            contentType: contentType,
            sizeBytes: buffer.Length,
            title: title,
            altText: altText);

        buffer.Position = 0;
        await blobs.WriteAsync(asset.BlobPath, buffer, cancellationToken).ConfigureAwait(false);

        var variants = new List<MediaVariantDocument>();
        if (transform.Supports(asset.ContentType))
        {
            buffer.Position = 0;
            var generated = await transform
                .GenerateAsync(buffer, asset.ContentType, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            try
            {
                foreach (var result in generated)
                {
                    var path = MediaBlobPaths.VariantPath(asset.Id, result.Variant, result.FileExtension);
                    result.Content.Position = 0;
                    await blobs.WriteAsync(path, result.Content, cancellationToken).ConfigureAwait(false);
                    variants.Add(new MediaVariantDocument
                    {
                        Name = result.Variant,
                        ContentType = result.ContentType,
                        SizeBytes = result.SizeBytes,
                        BlobPath = path,
                        ContentUrl = ContentUrl(asset.Id, result.Variant)
                    });
                }
            }
            finally
            {
                foreach (var result in generated)
                    await result.DisposeAsync().ConfigureAwait(false);
            }
        }

        await repository.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        return MediaAssetMapper.ToDocument(asset, variants);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (asset is null)
            return false;

        await blobs.DeleteAsync(asset.BlobPath, cancellationToken).ConfigureAwait(false);
        foreach (var path in MediaBlobPaths.KnownJpegVariantPaths(id))
            await blobs.DeleteAsync(path, cancellationToken).ConfigureAwait(false);

        await repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return true;
    }

    public async Task<Stream?> OpenContentAsync(
        Guid id,
        string? variant = null,
        CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (asset is null)
            return null;

        if (MediaVariants.IsOriginal(variant))
            return await blobs.OpenReadAsync(asset.BlobPath, cancellationToken).ConfigureAwait(false);

        var name = MediaVariants.Normalize(variant!);
        var path = MediaBlobPaths.VariantPath(id, name, ".jpg");
        return await blobs.OpenReadAsync(path, cancellationToken).ConfigureAwait(false);
    }

    private async Task<MediaAssetDocument> ToDocumentAsync(MediaAsset asset, CancellationToken cancellationToken)
    {
        var variants = new List<MediaVariantDocument>();
        if (transform.Supports(asset.ContentType))
        {
            foreach (var spec in MediaVariants.DefaultImageSpecs)
            {
                var path = MediaBlobPaths.VariantPath(asset.Id, spec.Name, ".jpg");
                if (!await blobs.ExistsAsync(path, cancellationToken).ConfigureAwait(false))
                    continue;

                var stream = await blobs.OpenReadAsync(path, cancellationToken).ConfigureAwait(false);
                if (stream is null)
                    continue;

                long size;
                await using (stream)
                    size = stream.CanSeek ? stream.Length : 0;

                variants.Add(new MediaVariantDocument
                {
                    Name = MediaVariants.Normalize(spec.Name),
                    ContentType = "image/jpeg",
                    SizeBytes = size,
                    BlobPath = path,
                    ContentUrl = ContentUrl(asset.Id, spec.Name)
                });
            }
        }

        return MediaAssetMapper.ToDocument(asset, variants);
    }

    private static string ContentUrl(Guid id, string variant) =>
        $"/admin/api/media/{id}/content?variant={MediaVariants.Normalize(variant)}";
}
