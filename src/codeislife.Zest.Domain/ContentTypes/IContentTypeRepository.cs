namespace codeislife.Zest.Domain.ContentTypes;

/// <summary>ContentType tanımı kalıcılık sözleşmesi.</summary>
public interface IContentTypeRepository
{
    Task<ContentTypeDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ContentTypeDefinition?> GetByAliasAsync(string alias, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContentTypeDefinition>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default);

    Task UpdateAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
