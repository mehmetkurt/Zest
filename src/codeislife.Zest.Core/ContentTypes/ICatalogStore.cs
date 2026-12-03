namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// Katalog kayıt store — product / product-category / project CRUD.
/// Admin draft≠publish; Public yalnızca yayınlanmış. Marketplace / cart yok.
/// </summary>
public interface ICatalogStore
{
    Task<IReadOnlyList<CatalogEntryDocument>> ListAsync(
        string? contentTypeAlias = null,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default);

    Task<CatalogEntryDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CatalogEntryDocument?> GetBySlugAsync(
        string contentTypeAlias,
        string slug,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default);

    Task<CatalogEntryDocument> CreateAsync(
        CatalogEntryInput input,
        CancellationToken cancellationToken = default);

    Task<CatalogEntryDocument?> UpdateAsync(
        Guid id,
        CatalogEntryInput input,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
