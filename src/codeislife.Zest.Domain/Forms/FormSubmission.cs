namespace codeislife.Zest.Domain.Forms;

/// <summary>Form gönderimi — alan değerleri anlık kopya olarak saklanır.</summary>
public sealed class FormSubmission
{
    private FormSubmission()
    {
    }

    public Guid Id { get; private set; }
    public Guid FormId { get; private set; }
    public string FormSlug { get; private set; } = string.Empty;
    public IReadOnlyDictionary<string, string> Values { get; private set; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public DateTimeOffset SubmittedAtUtc { get; private set; }

    public static FormSubmission Create(
        Guid formId,
        string formSlug,
        IReadOnlyDictionary<string, string> values,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(formSlug);
        ArgumentNullException.ThrowIfNull(values);
        if (formId == Guid.Empty)
            throw new ArgumentException("Form id is required.", nameof(formId));

        return new FormSubmission
        {
            Id = id ?? Guid.NewGuid(),
            FormId = formId,
            FormSlug = formSlug.Trim().ToLowerInvariant(),
            Values = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase),
            SubmittedAtUtc = utcNow ?? DateTimeOffset.UtcNow
        };
    }
}
