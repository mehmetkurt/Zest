using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Domain.ContentTypes;

/// <summary>ContentType JSON katalog alan tanımı (iskelet; full CPT değil).</summary>
public sealed class ContentTypeField
{
    private ContentTypeField()
    {
    }

    public string Key { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public ContentTypeFieldKind FieldKind { get; private set; } = ContentTypeFieldKind.Text;
    public bool Required { get; private set; }
    public int SortOrder { get; private set; }

    public static ContentTypeField Create(
        string key,
        string label,
        ContentTypeFieldKind fieldKind = ContentTypeFieldKind.Text,
        bool required = false,
        int sortOrder = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        var normalizedKey = NormalizeKey(key);
        if (string.IsNullOrWhiteSpace(normalizedKey))
            throw new ArgumentException("Field key is required.", nameof(key));

        return new ContentTypeField
        {
            Key = normalizedKey,
            Label = label.Trim(),
            FieldKind = fieldKind,
            Required = required,
            SortOrder = sortOrder
        };
    }

    public static string NormalizeKey(string value)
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
}
