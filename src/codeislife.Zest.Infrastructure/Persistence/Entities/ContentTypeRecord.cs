namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class ContentTypeRecord
{
    public Guid Id { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool UsesCanvas { get; set; }
    public bool IsSystem { get; set; }
    public string CatalogJson { get; set; } = "[]";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
