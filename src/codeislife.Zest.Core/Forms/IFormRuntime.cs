namespace codeislife.Zest.Core.Forms;

/// <summary>
/// Forms runtime — tanım CRUD + gönderim kabul/listeleme; koşullu görünürlük + çok adımlı şema.
/// </summary>
public interface IFormRuntime
{
    Task<IReadOnlyList<FormDefinitionDocument>> ListDefinitionsAsync(
        CancellationToken cancellationToken = default);

    Task<FormDefinitionDocument?> GetDefinitionAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<FormDefinitionDocument?> GetDefinitionBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    /// <summary>Yalnızca yayınlanmış tanım (Content/Public yüzeyi).</summary>
    Task<FormDefinitionDocument?> GetPublishedDefinitionBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<FormDefinitionDocument> CreateDefinitionAsync(
        string name,
        string? slug,
        string? description,
        IReadOnlyList<FormFieldInput> fields,
        bool publish = true,
        IReadOnlyList<FormStepInput>? steps = null,
        CancellationToken cancellationToken = default);

    Task<FormDefinitionDocument?> UpdateDefinitionAsync(
        Guid id,
        string name,
        string? slug,
        string? description,
        IReadOnlyList<FormFieldInput> fields,
        bool? publish = null,
        IReadOnlyList<FormStepInput>? steps = null,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteDefinitionAsync(Guid id, CancellationToken cancellationToken = default);

    Task<FormSubmissionResult> SubmitAsync(
        string slug,
        IReadOnlyDictionary<string, string?> values,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FormSubmissionDocument>> ListSubmissionsAsync(
        Guid formId,
        CancellationToken cancellationToken = default);

    Task<FormSubmissionDocument?> GetSubmissionAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default);
}
