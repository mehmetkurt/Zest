namespace codeislife.Zest.Domain.Forms;

/// <summary>Form gönderimi kalıcılık sözleşmesi (EF sonraki faz).</summary>
public interface IFormSubmissionRepository
{
    Task<FormSubmission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FormSubmission>> ListByFormIdAsync(
        Guid formId,
        CancellationToken cancellationToken = default);

    Task AddAsync(FormSubmission submission, CancellationToken cancellationToken = default);

    Task DeleteByFormIdAsync(Guid formId, CancellationToken cancellationToken = default);
}
