namespace codeislife.Zest.Domain.Contents;

/// <summary>DynamicPage aggregate kalıcılık sözleşmesi (EF sonraki faz).</summary>
public interface IDynamicPageRepository
{
    Task<DynamicPage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DynamicPage>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(DynamicPage page, CancellationToken cancellationToken = default);
    Task UpdateAsync(DynamicPage page, CancellationToken cancellationToken = default);
}
