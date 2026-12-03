using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;

namespace codeislife.Zest.Modules.Forms.Mapping;

internal static class FormMapper
{
    public static FormDefinitionDocument ToDocument(FormDefinition definition) => new()
    {
        Id = definition.Id,
        Name = definition.Name,
        Slug = definition.Slug,
        Description = definition.Description,
        IsPublished = definition.IsPublished,
        Fields = definition.Fields.Select(ToFieldDocument).ToList(),
        CreatedAtUtc = definition.CreatedAtUtc,
        UpdatedAtUtc = definition.UpdatedAtUtc
    };

    public static FormFieldDocument ToFieldDocument(FormField field) => new()
    {
        Key = field.Key,
        Label = field.Label,
        FieldType = field.FieldType,
        Required = field.Required,
        Placeholder = field.Placeholder,
        Options = field.Options,
        SortOrder = field.SortOrder
    };

    public static FormSubmissionDocument ToDocument(FormSubmission submission) => new()
    {
        Id = submission.Id,
        FormId = submission.FormId,
        FormSlug = submission.FormSlug,
        Values = submission.Values,
        SubmittedAtUtc = submission.SubmittedAtUtc
    };

    public static FormField ToField(FormFieldInput input, int fallbackSortOrder)
    {
        ArgumentNullException.ThrowIfNull(input);
        return FormField.Create(
            key: input.Key,
            label: input.Label,
            fieldType: input.FieldType,
            required: input.Required,
            placeholder: input.Placeholder,
            options: input.Options,
            sortOrder: input.SortOrder != 0 ? input.SortOrder : fallbackSortOrder);
    }
}
