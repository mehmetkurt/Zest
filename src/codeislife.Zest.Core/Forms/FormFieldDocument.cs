namespace codeislife.Zest.Core.Forms;

/// <summary>Form alanı DTO — Admin / Content API yüzeyi.</summary>
public sealed class FormFieldDocument
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public required FormFieldType FieldType { get; init; }
    public required bool Required { get; init; }
    public string? Placeholder { get; init; }
    public IReadOnlyList<string> Options { get; init; } = [];
    public required int SortOrder { get; init; }
}
