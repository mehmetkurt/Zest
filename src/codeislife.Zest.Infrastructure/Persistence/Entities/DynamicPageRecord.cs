namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class DynamicPageRecord
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public string DraftJson { get; set; } = "{}";
    public string? LiveJson { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public int LatestRevisionNumber { get; set; }
    public bool DraftDirtySincePublish { get; set; }
    public List<PageRevisionRecord> Revisions { get; set; } = [];
}

public sealed class PageRevisionRecord
{
    public Guid Id { get; set; }
    public Guid PageId { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string SnapshotJson { get; set; } = "{}";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string? Note { get; set; }
    public DynamicPageRecord? Page { get; set; }
}
