namespace codeislife.Zest.Core.Forms;

/// <summary>Form adımı oluşturma / güncelleme girdisi.</summary>
public sealed class FormStepInput
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public int SortOrder { get; init; }
}
