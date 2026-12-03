using codeislife.Zest.Core.Media;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Modules.Media.Mapping;

namespace codeislife.Zest.Modules.Media.Services;

/// <summary>Medya kütüphanesi — metadata + blob; transform yok.</summary>
public sealed class MediaLibrary(IMediaAssetRepository repository, IBlobStorage blobs) : IMediaLibrary
{
    public async Task<IReadOnlyList<MediaAssetDocument>> ListAsync(CancellationToken cancellationToken = default)
    {
        var assets = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return assets.Select(MediaAssetMapper.ToDocument).ToList();
    }

    public async Task<MediaAssetDocument?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return asset is null ? null : MediaAssetMapper.ToDocument(asset);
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
        await repository.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        return MediaAssetMapper.ToDocument(asset);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (asset is null)
            return false;

        await blobs.DeleteAsync(asset.BlobPath, cancellationToken).ConfigureAwait(false);
        await repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return true;
    }

    public async Task<Stream?> OpenContentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (asset is null)
            return null;

        return await blobs.OpenReadAsync(asset.BlobPath, cancellationToken).ConfigureAwait(false);
    }
}
