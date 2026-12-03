namespace codeislife.Zest.Domain.Contents;

/// <summary>Yayın anında alınan canvas anlık görüntüsü (revision).</summary>
public sealed class PageRevision
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid PageId { get; init; }
    public int Number { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public required PageCanvas Snapshot { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public string? Note { get; init; }
}
