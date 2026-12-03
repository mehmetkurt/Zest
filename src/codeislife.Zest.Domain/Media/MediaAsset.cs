namespace codeislife.Zest.Domain.Media;

/// <summary>
/// Medya varlık aggregate — içerik metadata; baytlar <c>IBlobStorage</c>’da.
/// </summary>
public sealed class MediaAsset
{
    private MediaAsset()
    {
    }

    public Guid Id { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string BlobPath { get; private set; } = string.Empty;
    public string? Title { get; private set; }
    public string? AltText { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static MediaAsset Create(
        string fileName,
        string contentType,
        long sizeBytes,
        string? title = null,
        string? altText = null,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentOutOfRangeException.ThrowIfNegative(sizeBytes);

        var now = utcNow ?? DateTimeOffset.UtcNow;
        var safeName = Path.GetFileName(fileName.Trim());
        if (string.IsNullOrWhiteSpace(safeName))
            throw new ArgumentException("File name is required.", nameof(fileName));

        var assetId = id ?? Guid.NewGuid();
        return new MediaAsset
        {
            Id = assetId,
            FileName = safeName,
            ContentType = contentType.Trim(),
            SizeBytes = sizeBytes,
            BlobPath = $"media/{assetId:N}/{safeName}",
            Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
            AltText = string.IsNullOrWhiteSpace(altText) ? null : altText.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void UpdateMetadata(string? title, string? altText, DateTimeOffset? utcNow = null)
    {
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        AltText = string.IsNullOrWhiteSpace(altText) ? null : altText.Trim();
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    /// <summary>Kalıcı store’dan aggregate yeniden kurma (EF / mapper).</summary>
    public static MediaAsset Rehydrate(
        Guid id,
        string fileName,
        string contentType,
        long sizeBytes,
        string blobPath,
        string? title,
        string? altText,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentException.ThrowIfNullOrWhiteSpace(blobPath);
        ArgumentOutOfRangeException.ThrowIfNegative(sizeBytes);
        if (id == Guid.Empty)
            throw new ArgumentException("Media asset id is required.", nameof(id));

        return new MediaAsset
        {
            Id = id,
            FileName = Path.GetFileName(fileName.Trim()),
            ContentType = contentType.Trim(),
            SizeBytes = sizeBytes,
            BlobPath = blobPath.Trim(),
            Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
            AltText = string.IsNullOrWhiteSpace(altText) ? null : altText.Trim(),
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
    }
}
