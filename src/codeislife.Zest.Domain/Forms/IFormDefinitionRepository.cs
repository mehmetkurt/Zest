namespace codeislife.Zest.Domain.Forms;

/// <summary>Form tanımı kalıcılık sözleşmesi (EF sonraki faz).</summary>
public interface IFormDefinitionRepository
{
    Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<FormDefinition?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FormDefinition>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(FormDefinition definition, CancellationToken cancellationToken = default);

    Task UpdateAsync(FormDefinition definition, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
