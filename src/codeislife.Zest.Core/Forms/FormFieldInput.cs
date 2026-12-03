namespace codeislife.Zest.Core.Forms;

/// <summary>Form alanı oluşturma / güncelleme girdisi.</summary>
public sealed class FormFieldInput
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public FormFieldType FieldType { get; init; } = FormFieldType.Text;
    public bool Required { get; init; }
    public string? Placeholder { get; init; }
    public IReadOnlyList<string>? Options { get; init; }
    public int SortOrder { get; init; }
    public string? StepKey { get; init; }
    public string? VisibleWhenFieldKey { get; init; }
    public string? VisibleWhenEquals { get; init; }
}
