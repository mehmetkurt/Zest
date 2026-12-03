namespace codeislife.Zest.Core.Forms;

/// <summary>Public submit sonucu — başarı veya alan hataları.</summary>
public sealed class FormSubmissionResult
{
    public required bool Succeeded { get; init; }
    public FormSubmissionDocument? Submission { get; init; }
    public IReadOnlyDictionary<string, string> Errors { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public static FormSubmissionResult Success(FormSubmissionDocument submission) => new()
    {
        Succeeded = true,
        Submission = submission
    };

    public static FormSubmissionResult Failure(IReadOnlyDictionary<string, string> errors) => new()
    {
        Succeeded = false,
        Errors = errors
    };
}
