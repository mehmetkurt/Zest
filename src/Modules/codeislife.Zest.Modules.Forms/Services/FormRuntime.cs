using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms.Mapping;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Modules.Forms.Services;

/// <summary>Forms runtime — tanım + gönderim; koşullu görünürlük + çok adımlı şema + teklif/partner seed + outbound notify.</summary>
public sealed class FormRuntime(
    IFormDefinitionRepository definitions,
    IFormSubmissionRepository submissions,
    IFormSubmissionNotifier? notifier = null,
    ILogger<FormRuntime>? logger = null) : IFormRuntime
{
    private int _seedGate;

    public async Task<IReadOnlyList<FormDefinitionDocument>> ListDefinitionsAsync(
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var items = await definitions.ListAsync(cancellationToken).ConfigureAwait(false);
        return items.Select(FormMapper.ToDocument).ToList();
    }

    public async Task<FormDefinitionDocument?> GetDefinitionAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var item = await definitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return item is null ? null : FormMapper.ToDocument(item);
    }

    public async Task<FormDefinitionDocument?> GetDefinitionBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var item = await definitions.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        return item is null ? null : FormMapper.ToDocument(item);
    }

    public async Task<FormDefinitionDocument?> GetPublishedDefinitionBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var document = await GetDefinitionBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        return document is { IsPublished: true } ? document : null;
    }

    public async Task<FormDefinitionDocument> CreateDefinitionAsync(
        string name,
        string? slug,
        string? description,
        IReadOnlyList<FormFieldInput> fields,
        bool publish = true,
        IReadOnlyList<FormStepInput>? steps = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(fields);
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);

        var definition = FormDefinition.Create(
            name: name,
            slug: slug,
            description: description,
            fields: MapFields(fields),
            publish: publish,
            steps: MapSteps(steps));

        await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        return FormMapper.ToDocument(definition);
    }

    public async Task<FormDefinitionDocument?> UpdateDefinitionAsync(
        Guid id,
        string name,
        string? slug,
        string? description,
        IReadOnlyList<FormFieldInput> fields,
        bool? publish = null,
        IReadOnlyList<FormStepInput>? steps = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(fields);
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);

        var definition = await definitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (definition is null)
            return null;

        definition.Update(
            name: name,
            slug: slug,
            description: description,
            fields: MapFields(fields),
            publish: publish,
            steps: MapSteps(steps));

        await definitions.UpdateAsync(definition, cancellationToken).ConfigureAwait(false);
        return FormMapper.ToDocument(definition);
    }

    public async Task<bool> DeleteDefinitionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var definition = await definitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (definition is null)
            return false;

        await submissions.DeleteByFormIdAsync(id, cancellationToken).ConfigureAwait(false);
        await definitions.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return true;
    }

    public async Task<FormSubmissionResult> SubmitAsync(
        string slug,
        IReadOnlyDictionary<string, string?> values,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentNullException.ThrowIfNull(values);
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);

        var definition = await definitions.GetBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
        if (definition is null || !definition.IsPublished)
        {
            return FormSubmissionResult.Failure(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["form"] = "Form bulunamadı veya yayınlanmamış."
            });
        }

        var errors = definition.ValidateSubmission(values);
        if (errors.Count > 0)
            return FormSubmissionResult.Failure(errors);

        var normalized = definition.NormalizeSubmissionValues(values);
        var submission = FormSubmission.Create(definition.Id, definition.Slug, normalized);
        await submissions.AddAsync(submission, cancellationToken).ConfigureAwait(false);

        var document = FormMapper.ToDocument(submission);
        await TryNotifyAsync(FormMapper.ToDocument(definition), document, cancellationToken)
            .ConfigureAwait(false);
        return FormSubmissionResult.Success(document);
    }

    private async Task TryNotifyAsync(
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken)
    {
        if (notifier is null)
            return;

        try
        {
            await notifier.NotifyAsync(definition, submission, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            // Inbox zaten yazıldı — outbound asla submit’i bozmaz.
            logger?.LogWarning(
                ex,
                "Form outbound notify failed for {Slug} {SubmissionId}",
                definition.Slug,
                submission.Id);
        }
    }

    public async Task<IReadOnlyList<FormSubmissionDocument>> ListSubmissionsAsync(
        Guid formId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var items = await submissions.ListByFormIdAsync(formId, cancellationToken).ConfigureAwait(false);
        return items.Select(FormMapper.ToDocument).ToList();
    }

    public async Task<FormSubmissionDocument?> GetSubmissionAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken).ConfigureAwait(false);
        var item = await submissions.GetByIdAsync(submissionId, cancellationToken).ConfigureAwait(false);
        return item is null ? null : FormMapper.ToDocument(item);
    }

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (Interlocked.Exchange(ref _seedGate, 1) == 1)
        {
            await EnsureQuoteSeedAsync(cancellationToken).ConfigureAwait(false);
            await EnsurePartnerSeedAsync(cancellationToken).ConfigureAwait(false);
            return;
        }

        var existing = await definitions.GetBySlugAsync(ZestFormSeeds.ContactSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is null)
        {
            try
            {
                await definitions.AddAsync(ZestFormSeeds.CreateContactForm(), cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (InvalidOperationException)
            {
                // Yarış: başka çağrı seed’ledi.
            }
        }

        await EnsureQuoteSeedAsync(cancellationToken).ConfigureAwait(false);
        await EnsurePartnerSeedAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureQuoteSeedAsync(CancellationToken cancellationToken)
    {
        var existing = await definitions.GetBySlugAsync(ZestFormSeeds.QuoteSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await definitions.AddAsync(ZestFormSeeds.CreateQuoteForm(), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    private async Task EnsurePartnerSeedAsync(CancellationToken cancellationToken)
    {
        var existing = await definitions.GetBySlugAsync(ZestFormSeeds.PartnerSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await definitions.AddAsync(ZestFormSeeds.CreatePartnerForm(), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    private static List<FormField> MapFields(IReadOnlyList<FormFieldInput> fields)
    {
        if (fields.Count == 0)
            throw new ArgumentException("At least one field is required.", nameof(fields));

        return fields
            .Select((field, index) => FormMapper.ToField(field, index + 1))
            .ToList();
    }

    private static List<FormStep> MapSteps(IReadOnlyList<FormStepInput>? steps)
    {
        if (steps is null || steps.Count == 0)
            return [];

        return steps
            .Select((step, index) => FormMapper.ToStep(step, index + 1))
            .ToList();
    }
}
