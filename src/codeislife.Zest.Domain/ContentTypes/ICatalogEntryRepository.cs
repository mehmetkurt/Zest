namespace codeislife.Zest.Domain.ContentTypes;

/// <summary>Katalog kayıt kalıcılık sözleşmesi.</summary>
public interface ICatalogEntryRepository
{
    Task<CatalogEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CatalogEntry?> GetBySlugAsync(
        string contentTypeAlias,
        string slug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogEntry>> ListAsync(
        string? contentTypeAlias = null,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default);

    Task AddAsync(CatalogEntry entry, CancellationToken cancellationToken = default);

    Task UpdateAsync(CatalogEntry entry, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
