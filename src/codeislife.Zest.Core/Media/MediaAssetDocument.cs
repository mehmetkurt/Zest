namespace codeislife.Zest.Core.Media;

/// <summary>Medya varlık DTO — Admin API / picker yüzeyi.</summary>
public sealed class MediaAssetDocument
{
    public required Guid Id { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required long SizeBytes { get; init; }
    public required string BlobPath { get; init; }
    public string? Title { get; init; }
    public string? AltText { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required DateTimeOffset UpdatedAtUtc { get; init; }

    /// <summary>Admin içerik URL’i (blob stream endpoint).</summary>
    public string ContentUrl => $"/admin/api/media/{Id}/content";
}
