namespace codeislife.Zest.Core.Forms;

/// <summary>Form tanımı DTO — Admin / Content API yüzeyi.</summary>
public sealed class FormDefinitionDocument
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public required bool IsPublished { get; init; }
    public IReadOnlyList<FormStepDocument> Steps { get; init; } = [];
    public required IReadOnlyList<FormFieldDocument> Fields { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required DateTimeOffset UpdatedAtUtc { get; init; }
}
