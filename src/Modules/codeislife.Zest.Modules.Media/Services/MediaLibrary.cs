using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Modules.Media.Mapping;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Modules.Media.Services;

/// <summary>Medya kütüphanesi — metadata + blob + WebP transform + on-demand regenerate.</summary>
public sealed class MediaLibrary(
    IMediaAssetRepository repository,
    IBlobStorage blobs,
    IMediaTransformPipeline transform,
    IOptions<ZestMediaOptions>? mediaOptions = null) : IMediaLibrary
{
    private readonly ZestMediaOptions _mediaOptions = mediaOptions?.Value ?? new ZestMediaOptions();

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

        MediaAltRules.EnsureAltOrThrow(contentType, altText, _mediaOptions.RequireAlt);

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
            variants.AddRange(await WriteGeneratedVariantsAsync(
                    asset.Id,
                    buffer,
                    asset.ContentType,
                    specs: null,
                    cancellationToken)
                .ConfigureAwait(false));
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
        foreach (var path in MediaBlobPaths.KnownCleanupVariantPaths(id))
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
        var deliveryPath = MediaBlobPaths.VariantPath(id, name, MediaVariants.DeliveryExtension);
        var stream = await blobs.OpenReadAsync(deliveryPath, cancellationToken).ConfigureAwait(false);
        if (stream is not null)
            return stream;

        var legacyPath = MediaBlobPaths.VariantPath(id, name, MediaVariants.LegacyJpegExtension);
        stream = await blobs.OpenReadAsync(legacyPath, cancellationToken).ConfigureAwait(false);
        if (stream is not null)
            return stream;

        if (!transform.Supports(asset.ContentType))
            return null;

        // On-demand: eksik varyantları üret, istenen path’i yeniden aç.
        await RegenerateVariantsCoreAsync(asset, force: false, cancellationToken).ConfigureAwait(false);
        return await blobs.OpenReadAsync(deliveryPath, cancellationToken).ConfigureAwait(false);
    }

    public async Task<MediaAssetDocument?> RegenerateVariantsAsync(
        Guid id,
        bool force = false,
        CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (asset is null)
            return null;

        await RegenerateVariantsCoreAsync(asset, force, cancellationToken).ConfigureAwait(false);
        return await ToDocumentAsync(asset, cancellationToken).ConfigureAwait(false);
    }

    private async Task RegenerateVariantsCoreAsync(
        MediaAsset asset,
        bool force,
        CancellationToken cancellationToken)
    {
        if (!transform.Supports(asset.ContentType))
            return;

        IReadOnlyList<MediaVariantSpec> specs;
        if (force)
        {
            foreach (var path in MediaBlobPaths.KnownCleanupVariantPaths(asset.Id))
                await blobs.DeleteAsync(path, cancellationToken).ConfigureAwait(false);
            specs = MediaVariants.DefaultImageSpecs;
        }
        else
        {
            var missing = new List<MediaVariantSpec>();
            foreach (var spec in MediaVariants.DefaultImageSpecs)
            {
                var path = MediaBlobPaths.VariantPath(asset.Id, spec.Name, MediaVariants.DeliveryExtension);
                if (!await blobs.ExistsAsync(path, cancellationToken).ConfigureAwait(false))
                    missing.Add(spec);
            }

            if (missing.Count == 0)
                return;

            specs = missing;
        }

        await using var source = await blobs.OpenReadAsync(asset.BlobPath, cancellationToken).ConfigureAwait(false);
        if (source is null)
            return;

        await WriteGeneratedVariantsAsync(asset.Id, source, asset.ContentType, specs, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<List<MediaVariantDocument>> WriteGeneratedVariantsAsync(
        Guid assetId,
        Stream source,
        string contentType,
        IReadOnlyList<MediaVariantSpec>? specs,
        CancellationToken cancellationToken)
    {
        var variants = new List<MediaVariantDocument>();
        var generated = await transform
            .GenerateAsync(source, contentType, specs, cancellationToken)
            .ConfigureAwait(false);

        try
        {
            foreach (var result in generated)
            {
                var path = MediaBlobPaths.VariantPath(assetId, result.Variant, result.FileExtension);
                result.Content.Position = 0;
                await blobs.WriteAsync(path, result.Content, cancellationToken).ConfigureAwait(false);
                variants.Add(new MediaVariantDocument
                {
                    Name = result.Variant,
                    ContentType = result.ContentType,
                    SizeBytes = result.SizeBytes,
                    BlobPath = path,
                    ContentUrl = ContentUrl(assetId, result.Variant)
                });
            }
        }
        finally
        {
            foreach (var result in generated)
                await result.DisposeAsync().ConfigureAwait(false);
        }

        return variants;
    }

    private async Task<MediaAssetDocument> ToDocumentAsync(MediaAsset asset, CancellationToken cancellationToken)
    {
        var variants = new List<MediaVariantDocument>();
        if (transform.Supports(asset.ContentType))
        {
            foreach (var spec in MediaVariants.DefaultImageSpecs)
            {
                var discovered = await TryDiscoverVariantAsync(asset.Id, spec.Name, cancellationToken)
                    .ConfigureAwait(false);
                if (discovered is not null)
                    variants.Add(discovered);
            }
        }

        return MediaAssetMapper.ToDocument(asset, variants);
    }

    private async Task<MediaVariantDocument?> TryDiscoverVariantAsync(
        Guid assetId,
        string variantName,
        CancellationToken cancellationToken)
    {
        var name = MediaVariants.Normalize(variantName);
        var candidates = new (string Path, string ContentType)[]
        {
            (MediaBlobPaths.VariantPath(assetId, name, MediaVariants.DeliveryExtension),
                MediaVariants.DeliveryContentType),
            (MediaBlobPaths.VariantPath(assetId, name, MediaVariants.LegacyJpegExtension),
                MediaVariants.LegacyJpegContentType)
        };

        foreach (var (path, contentType) in candidates)
        {
            if (!await blobs.ExistsAsync(path, cancellationToken).ConfigureAwait(false))
                continue;

            var stream = await blobs.OpenReadAsync(path, cancellationToken).ConfigureAwait(false);
            if (stream is null)
                continue;

            long size;
            await using (stream)
                size = stream.CanSeek ? stream.Length : 0;

            return new MediaVariantDocument
            {
                Name = name,
                ContentType = contentType,
                SizeBytes = size,
                BlobPath = path,
                ContentUrl = ContentUrl(assetId, name)
            };
        }

        return null;
    }

    private static string ContentUrl(Guid id, string variant) =>
        $"/admin/api/media/{id}/content?variant={MediaVariants.Normalize(variant)}";
}
