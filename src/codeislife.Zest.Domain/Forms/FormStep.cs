namespace codeislife.Zest.Domain.Forms;

/// <summary>Form tanımı içindeki adım değeri nesnesi (çok adımlı akış).</summary>
public sealed class FormStep
{
    private FormStep()
    {
    }

    public string Key { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }

    public static FormStep Create(string key, string title, int sortOrder = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var normalizedKey = FormField.NormalizeKey(key);
        if (string.IsNullOrWhiteSpace(normalizedKey))
            throw new ArgumentException("Step key is required.", nameof(key));

        return new FormStep
        {
            Key = normalizedKey,
            Title = title.Trim(),
            SortOrder = sortOrder
        };
    }
}
