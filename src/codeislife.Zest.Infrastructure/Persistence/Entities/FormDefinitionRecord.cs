namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class FormDefinitionRecord
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublished { get; set; }
    public string FieldsJson { get; set; } = "[]";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}

public sealed class FormSubmissionRecord
{
    public Guid Id { get; set; }
    public Guid FormId { get; set; }
    public string FormSlug { get; set; } = string.Empty;
    public string ValuesJson { get; set; } = "{}";
    public DateTimeOffset SubmittedAtUtc { get; set; }
}
