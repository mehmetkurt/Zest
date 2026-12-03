namespace codeislife.Zest.Core.Forms;

/// <summary>Form gönderimi DTO — Admin inceleme yüzeyi.</summary>
public sealed class FormSubmissionDocument
{
    public required Guid Id { get; init; }
    public required Guid FormId { get; init; }
    public required string FormSlug { get; init; }
    public required IReadOnlyDictionary<string, string> Values { get; init; }
    public required DateTimeOffset SubmittedAtUtc { get; init; }
}
