using codeislife.Zest.Core.Forms;

namespace codeislife.Zest.Domain.Forms;

/// <summary>Form tanımı içindeki alan değeri nesnesi.</summary>
public sealed class FormField
{
    private FormField()
    {
    }

    public string Key { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public FormFieldType FieldType { get; private set; }
    public bool Required { get; private set; }
    public string? Placeholder { get; private set; }
    public IReadOnlyList<string> Options { get; private set; } = [];
    public int SortOrder { get; private set; }
    public string? StepKey { get; private set; }
    public string? VisibleWhenFieldKey { get; private set; }
    public string? VisibleWhenEquals { get; private set; }

    public static FormField Create(
        string key,
        string label,
        FormFieldType fieldType,
        bool required = false,
        string? placeholder = null,
        IEnumerable<string>? options = null,
        int sortOrder = 0,
        string? stepKey = null,
        string? visibleWhenFieldKey = null,
        string? visibleWhenEquals = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        var normalizedKey = NormalizeKey(key);
        if (string.IsNullOrWhiteSpace(normalizedKey))
            throw new ArgumentException("Field key is required.", nameof(key));

        var optionList = (options ?? [])
            .Select(o => o?.Trim())
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Select(o => o!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (fieldType == FormFieldType.Select && optionList.Count == 0)
            throw new ArgumentException("Select fields require at least one option.", nameof(options));

        var normalizedStep = string.IsNullOrWhiteSpace(stepKey) ? null : NormalizeKey(stepKey);
        var normalizedWhen = string.IsNullOrWhiteSpace(visibleWhenFieldKey)
            ? null
            : NormalizeKey(visibleWhenFieldKey);

        if (normalizedWhen is not null
            && string.Equals(normalizedWhen, normalizedKey, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Visibility cannot depend on the same field.", nameof(visibleWhenFieldKey));

        return new FormField
        {
            Key = normalizedKey,
            Label = label.Trim(),
            FieldType = fieldType,
            Required = required,
            Placeholder = string.IsNullOrWhiteSpace(placeholder) ? null : placeholder.Trim(),
            Options = optionList,
            SortOrder = sortOrder,
            StepKey = normalizedStep,
            VisibleWhenFieldKey = normalizedWhen,
            VisibleWhenEquals = string.IsNullOrWhiteSpace(visibleWhenEquals)
                ? null
                : visibleWhenEquals.Trim()
        };
    }

    public static string NormalizeKey(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var trimmed = key.Trim().ToLowerInvariant();
        if (trimmed.Length == 0)
            return string.Empty;

        Span<char> buffer = stackalloc char[trimmed.Length];
        var written = 0;
        var previousDash = false;
        foreach (var ch in trimmed)
        {
            if (char.IsAsciiLetterOrDigit(ch))
            {
                buffer[written++] = ch;
                previousDash = false;
                continue;
            }

            if (previousDash)
                continue;

            buffer[written++] = '-';
            previousDash = true;
        }

        return new string(buffer[..written]).Trim('-');
    }
}
