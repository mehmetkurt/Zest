namespace codeislife.Zest.Domain.ContentTypes;

/// <summary>
/// ContentType tanımı — canvas yanında JSON katalog iskeleti (full CPT / Umbraco document type değil).
/// </summary>
public sealed class ContentTypeDefinition
{
    private readonly List<ContentTypeField> _fields = [];

    private ContentTypeDefinition()
    {
    }

    public Guid Id { get; private set; }
    public string Alias { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    /// <summary>Canvas Row/Cell/Widget gövde kullanır (ör. DynamicPage).</summary>
    public bool UsesCanvas { get; private set; }

    /// <summary>Seed / sistem tipi — silinemez.</summary>
    public bool IsSystem { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public IReadOnlyList<ContentTypeField> Fields => _fields;

    public static ContentTypeDefinition Create(
        string alias,
        string name,
        string? description = null,
        bool usesCanvas = false,
        bool isSystem = false,
        IEnumerable<ContentTypeField>? fields = null,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedAlias = NormalizeAlias(alias);
        if (string.IsNullOrWhiteSpace(normalizedAlias))
            throw new ArgumentException("Alias is required.", nameof(alias));

        var now = utcNow ?? DateTimeOffset.UtcNow;
        var definition = new ContentTypeDefinition
        {
            Id = id ?? Guid.NewGuid(),
            Alias = normalizedAlias,
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            UsesCanvas = usesCanvas,
            IsSystem = isSystem,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        definition.ReplaceFields(fields ?? []);
        return definition;
    }

    public void Update(
        string name,
        string? description,
        bool? usesCanvas = null,
        IEnumerable<ContentTypeField>? fields = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (usesCanvas.HasValue)
            UsesCanvas = usesCanvas.Value;

        if (fields is not null)
            ReplaceFields(fields);

        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    /// <summary>Kalıcı store’dan aggregate yeniden kurma (EF / mapper).</summary>
    public static ContentTypeDefinition Rehydrate(
        Guid id,
        string alias,
        string name,
        string? description,
        bool usesCanvas,
        bool isSystem,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc,
        IEnumerable<ContentTypeField> fields)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(fields);
        if (id == Guid.Empty)
            throw new ArgumentException("Content type id is required.", nameof(id));

        var definition = new ContentTypeDefinition
        {
            Id = id,
            Alias = NormalizeAlias(alias),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            UsesCanvas = usesCanvas,
            IsSystem = isSystem,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
        definition.ReplaceFields(fields);
        return definition;
    }

    public static string NormalizeAlias(string value)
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

    private void ReplaceFields(IEnumerable<ContentTypeField> fields)
    {
        var list = fields.ToList();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in list)
        {
            ArgumentNullException.ThrowIfNull(field);
            if (!keys.Add(field.Key))
                throw new ArgumentException($"Duplicate field key '{field.Key}'.", nameof(fields));
        }

        _fields.Clear();
        _fields.AddRange(list.OrderBy(f => f.SortOrder).ThenBy(f => f.Key, StringComparer.Ordinal));
    }
}
