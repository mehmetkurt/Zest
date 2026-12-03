namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class CatalogEntryRecord
{
    public Guid Id { get; set; }
    public string ContentTypeAlias { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public string ValuesJson { get; set; } = "{}";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
