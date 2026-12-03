namespace codeislife.Zest.Core.ContentTypes;

/// <summary>Katalog kaydı DTO’su — tip alias + alan değerleri (full CPT değil).</summary>
public sealed class CatalogEntryDocument
{
    public required Guid Id { get; init; }
    public required string ContentTypeAlias { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public bool IsPublished { get; init; }
    public IReadOnlyDictionary<string, string> Values { get; init; }
        = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset UpdatedAtUtc { get; init; }
}
