using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Domain.ContentTypes;

/// <summary>
/// Katalog kaydı aggregate — ContentType alias + JSON alan değerleri (full CPT değil).
/// </summary>
public sealed class CatalogEntry
{
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    private CatalogEntry()
    {
    }

    public Guid Id { get; private set; }
    public string ContentTypeAlias { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsPublished { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public IReadOnlyDictionary<string, string> Values => _values;

    public static CatalogEntry Create(
        string contentTypeAlias,
        string title,
        string? slug = null,
        bool publish = false,
        IReadOnlyDictionary<string, string?>? values = null,
        Guid? id = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var alias = ContentTypeDefinition.NormalizeAlias(contentTypeAlias);
        if (string.IsNullOrWhiteSpace(alias))
            throw new ArgumentException("Content type alias is required.", nameof(contentTypeAlias));

        var now = utcNow ?? DateTimeOffset.UtcNow;
        var normalizedSlug = NormalizeSlug(string.IsNullOrWhiteSpace(slug) ? title : slug);
        if (string.IsNullOrWhiteSpace(normalizedSlug))
            throw new ArgumentException("Slug is required.", nameof(slug));

        var entry = new CatalogEntry
        {
            Id = id ?? Guid.NewGuid(),
            ContentTypeAlias = alias,
            Title = title.Trim(),
            Slug = normalizedSlug,
            IsPublished = publish,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        entry.ReplaceValues(values);
        return entry;
    }

    public void Update(
        string title,
        string? slug,
        bool? publish = null,
        IReadOnlyDictionary<string, string?>? values = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        Title = title.Trim();
        Slug = NormalizeSlug(string.IsNullOrWhiteSpace(slug) ? Title : slug);
        if (publish.HasValue)
            IsPublished = publish.Value;
        if (values is not null)
            ReplaceValues(values);

        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void SetPublished(bool published, DateTimeOffset? utcNow = null)
    {
        IsPublished = published;
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    public string? GetValue(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return _values.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>Fiyat gösterilsin mi — <c>show-price</c> true ve fiyat dolu.</summary>
    public bool ShouldDisplayPrice()
    {
        var show = GetValue(ZestCatalogFieldKeys.ShowPrice);
        if (!IsTruthy(show))
            return false;

        var price = GetValue(ZestCatalogFieldKeys.Price);
        return !string.IsNullOrWhiteSpace(price);
    }

    public static CatalogEntry Rehydrate(
        Guid id,
        string contentTypeAlias,
        string title,
        string slug,
        bool isPublished,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc,
        IReadOnlyDictionary<string, string> values)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentNullException.ThrowIfNull(values);
        if (id == Guid.Empty)
            throw new ArgumentException("Catalog entry id is required.", nameof(id));

        var entry = new CatalogEntry
        {
            Id = id,
            ContentTypeAlias = ContentTypeDefinition.NormalizeAlias(contentTypeAlias),
            Title = title.Trim(),
            Slug = NormalizeSlug(slug),
            IsPublished = isPublished,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
        foreach (var pair in values)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
                continue;
            entry._values[ContentTypeField.NormalizeKey(pair.Key)] = pair.Value.Trim();
        }

        return entry;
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

    private void ReplaceValues(IReadOnlyDictionary<string, string?>? values)
    {
        _values.Clear();
        if (values is null)
            return;

        foreach (var pair in values)
        {
            if (string.IsNullOrWhiteSpace(pair.Key))
                continue;
            var key = ContentTypeField.NormalizeKey(pair.Key);
            if (string.IsNullOrWhiteSpace(key))
                continue;
            if (string.IsNullOrWhiteSpace(pair.Value))
                continue;
            _values[key] = pair.Value.Trim();
        }
    }

    private static bool IsTruthy(string? value)
        => !string.IsNullOrWhiteSpace(value)
           && (value.Equals("true", StringComparison.OrdinalIgnoreCase)
               || value.Equals("1", StringComparison.Ordinal)
               || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
               || value.Equals("on", StringComparison.OrdinalIgnoreCase));
}
