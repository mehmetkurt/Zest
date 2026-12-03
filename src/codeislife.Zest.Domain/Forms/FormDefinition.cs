using codeislife.Zest.Core.Forms;

namespace codeislife.Zest.Domain.Forms;

/// <summary>Form tanımı aggregate — alan şeması, adımlar, koşullu görünürlük; gönderimler ayrı.</summary>
public sealed class FormDefinition
{
    private readonly List<FormField> _fields = [];
    private readonly List<FormStep> _steps = [];

    private FormDefinition()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public IReadOnlyList<FormField> Fields => _fields;
    public IReadOnlyList<FormStep> Steps => _steps;

    public static FormDefinition Create(
        string name,
        string? slug = null,
        string? description = null,
        IEnumerable<FormField>? fields = null,
        bool publish = true,
        IEnumerable<FormStep>? steps = null,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var now = utcNow ?? DateTimeOffset.UtcNow;
        var normalizedSlug = NormalizeSlug(slug ?? name);
        if (string.IsNullOrWhiteSpace(normalizedSlug))
            throw new ArgumentException("Slug is required.", nameof(slug));

        var definition = new FormDefinition
        {
            Id = id ?? Guid.NewGuid(),
            Name = name.Trim(),
            Slug = normalizedSlug,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsPublished = publish,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        definition.ReplaceSteps(steps ?? []);
        definition.ReplaceFields(fields ?? []);
        return definition;
    }

    public void Update(
        string name,
        string? slug,
        string? description,
        IEnumerable<FormField> fields,
        bool? publish = null,
        IEnumerable<FormStep>? steps = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(fields);

        Name = name.Trim();
        Slug = NormalizeSlug(string.IsNullOrWhiteSpace(slug) ? Name : slug);
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (publish.HasValue)
            IsPublished = publish.Value;

        ReplaceSteps(steps ?? []);
        ReplaceFields(fields);
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void SetPublished(bool published, DateTimeOffset? utcNow = null)
    {
        IsPublished = published;
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    /// <summary>Kalıcı store’dan aggregate yeniden kurma (EF / mapper).</summary>
    public static FormDefinition Rehydrate(
        Guid id,
        string name,
        string slug,
        string? description,
        bool isPublished,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc,
        IEnumerable<FormField> fields,
        IEnumerable<FormStep>? steps = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentNullException.ThrowIfNull(fields);
        if (id == Guid.Empty)
            throw new ArgumentException("Form id is required.", nameof(id));

        var definition = new FormDefinition
        {
            Id = id,
            Name = name.Trim(),
            Slug = NormalizeSlug(slug),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsPublished = isPublished,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
        definition.ReplaceSteps(steps ?? []);
        definition.ReplaceFields(fields);
        return definition;
    }

    /// <summary>Alanın gönderilen değerlere göre görünür olup olmadığını hesaplar.</summary>
    public bool IsFieldVisible(FormField field, IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(values);

        if (string.IsNullOrWhiteSpace(field.VisibleWhenFieldKey))
            return true;

        values.TryGetValue(field.VisibleWhenFieldKey, out var raw);
        var actual = raw?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(field.VisibleWhenEquals))
            return !string.IsNullOrWhiteSpace(actual) && !IsFalsy(actual);

        return string.Equals(actual, field.VisibleWhenEquals, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Gönderim değerlerini alan şemasına göre doğrular; yalnızca görünür alanlar.</summary>
    public IReadOnlyDictionary<string, string> ValidateSubmission(IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in _fields.OrderBy(f => f.SortOrder).ThenBy(f => f.Key, StringComparer.Ordinal))
        {
            if (!IsFieldVisible(field, values))
                continue;

            values.TryGetValue(field.Key, out var raw);
            var value = raw?.Trim() ?? string.Empty;

            // Zorunlu checkbox = açık onay (KVKK); boş/"false" kabul edilmez.
            if (field.Required && field.FieldType == FormFieldType.Checkbox)
            {
                if (!IsTruthy(value))
                {
                    errors[field.Key] = $"{field.Label} onaylanmalıdır.";
                    continue;
                }
            }
            else if (field.Required && string.IsNullOrWhiteSpace(value))
            {
                errors[field.Key] = $"{field.Label} zorunludur.";
                continue;
            }

            if (string.IsNullOrWhiteSpace(value))
                continue;

            switch (field.FieldType)
            {
                case FormFieldType.Email when !LooksLikeEmail(value):
                    errors[field.Key] = $"{field.Label} geçerli bir e-posta olmalıdır.";
                    break;
                case FormFieldType.Number when !decimal.TryParse(value, out _):
                    errors[field.Key] = $"{field.Label} sayı olmalıdır.";
                    break;
                case FormFieldType.Checkbox:
                    if (!IsTruthy(value) && !IsFalsy(value))
                        errors[field.Key] = $"{field.Label} geçerli bir onay değeri olmalıdır.";
                    break;
                case FormFieldType.Select when !field.Options.Contains(value, StringComparer.OrdinalIgnoreCase):
                    errors[field.Key] = $"{field.Label} için geçersiz seçim.";
                    break;
            }
        }

        return errors;
    }

    public IReadOnlyDictionary<string, string> NormalizeSubmissionValues(
        IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var normalized = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in _fields)
        {
            if (!IsFieldVisible(field, values))
                continue;

            values.TryGetValue(field.Key, out var raw);
            var value = raw?.Trim() ?? string.Empty;

            if (field.FieldType == FormFieldType.Checkbox)
            {
                normalized[field.Key] = IsTruthy(value) ? "true" : "false";
                continue;
            }

            if (!string.IsNullOrWhiteSpace(value))
                normalized[field.Key] = value;
        }

        return normalized;
    }

    private void ReplaceSteps(IEnumerable<FormStep> steps)
    {
        var list = steps.ToList();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var step in list)
        {
            ArgumentNullException.ThrowIfNull(step);
            if (!keys.Add(step.Key))
                throw new ArgumentException($"Duplicate step key '{step.Key}'.", nameof(steps));
        }

        _steps.Clear();
        _steps.AddRange(list.OrderBy(s => s.SortOrder).ThenBy(s => s.Key, StringComparer.Ordinal));
    }

    private void ReplaceFields(IEnumerable<FormField> fields)
    {
        var list = fields.ToList();
        if (list.Count == 0)
            throw new ArgumentException("At least one field is required.", nameof(fields));

        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in list)
        {
            ArgumentNullException.ThrowIfNull(field);
            if (!keys.Add(field.Key))
                throw new ArgumentException($"Duplicate field key '{field.Key}'.", nameof(fields));
        }

        var stepKeys = new HashSet<string>(_steps.Select(s => s.Key), StringComparer.OrdinalIgnoreCase);
        if (stepKeys.Count > 0)
        {
            foreach (var field in list)
            {
                if (string.IsNullOrWhiteSpace(field.StepKey))
                    continue;
                if (!stepKeys.Contains(field.StepKey))
                    throw new ArgumentException(
                        $"Field '{field.Key}' references unknown step '{field.StepKey}'.",
                        nameof(fields));
            }
        }
        else
        {
            foreach (var field in list)
            {
                if (!string.IsNullOrWhiteSpace(field.StepKey))
                    throw new ArgumentException(
                        $"Field '{field.Key}' has step '{field.StepKey}' but form has no steps.",
                        nameof(fields));
            }
        }

        foreach (var field in list)
        {
            if (string.IsNullOrWhiteSpace(field.VisibleWhenFieldKey))
                continue;
            if (!keys.Contains(field.VisibleWhenFieldKey))
                throw new ArgumentException(
                    $"Field '{field.Key}' visibility references unknown field '{field.VisibleWhenFieldKey}'.",
                    nameof(fields));
        }

        _fields.Clear();
        _fields.AddRange(list.OrderBy(f => f.SortOrder).ThenBy(f => f.Key, StringComparer.Ordinal));
    }

    public static string NormalizeSlug(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var trimmed = value.Trim().ToLowerInvariant();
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

    private static bool LooksLikeEmail(string value)
        => value.Contains('@', StringComparison.Ordinal)
           && value.IndexOf('@') > 0
           && value.IndexOf('@') < value.Length - 1;

    private static bool IsTruthy(string value)
        => value.Equals("true", StringComparison.OrdinalIgnoreCase)
           || value.Equals("1", StringComparison.Ordinal)
           || value.Equals("on", StringComparison.OrdinalIgnoreCase)
           || value.Equals("yes", StringComparison.OrdinalIgnoreCase);

    private static bool IsFalsy(string value)
        => value.Equals("false", StringComparison.OrdinalIgnoreCase)
           || value.Equals("0", StringComparison.Ordinal)
           || value.Equals("off", StringComparison.OrdinalIgnoreCase)
           || value.Equals("no", StringComparison.OrdinalIgnoreCase);
}
