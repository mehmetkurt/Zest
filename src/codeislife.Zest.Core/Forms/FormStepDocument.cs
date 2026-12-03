namespace codeislife.Zest.Core.Forms;

/// <summary>Form adımı DTO — çok adımlı akış (builder + Content API).</summary>
public sealed class FormStepDocument
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required int SortOrder { get; init; }
}
