using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Domain.Contents;

/// <summary>
/// Dinamik sayfa aggregate — draft gövde ile live gövde ayrı tutulur (Save ≠ Publish).
/// </summary>
public sealed class DynamicPage
{
    private readonly List<PageRevision> _revisions = [];
    private bool _draftDirtySincePublish;

    private DynamicPage()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public PagePublicationStatus Status { get; private set; } = PagePublicationStatus.Draft;
    public PageCanvas Draft { get; private set; } = new();
    public PageCanvas? Live { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public DateTimeOffset? PublishedAtUtc { get; private set; }
    public int LatestRevisionNumber { get; private set; }
    public IReadOnlyList<PageRevision> Revisions => _revisions;

    /// <summary>Yayınlanmış içerik varken draft’ta kaydedilmemiş değişiklik var mı?</summary>
    public bool HasUnpublishedChanges =>
        Status == PagePublicationStatus.Published && (Live is null || _draftDirtySincePublish);

    public static DynamicPage Create(string title, string? slug = null, DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var now = utcNow ?? DateTimeOffset.UtcNow;
        var normalizedSlug = NormalizeSlug(slug ?? title);

        return new DynamicPage
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Slug = normalizedSlug,
            Status = PagePublicationStatus.Draft,
            Draft = new PageCanvas(),
            Live = null,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            PublishedAtUtc = null,
            LatestRevisionNumber = 0,
            _draftDirtySincePublish = false
        };
    }

    /// <summary>Kalıcı store’dan aggregate yeniden kurma (EF / mapper).</summary>
    public static DynamicPage Rehydrate(
        Guid id,
        string title,
        string slug,
        PagePublicationStatus status,
        PageCanvas draft,
        PageCanvas? live,
        DateTimeOffset createdAtUtc,
        DateTimeOffset updatedAtUtc,
        DateTimeOffset? publishedAtUtc,
        int latestRevisionNumber,
        bool draftDirtySincePublish,
        IEnumerable<PageRevision>? revisions = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentNullException.ThrowIfNull(draft);
        if (id == Guid.Empty)
            throw new ArgumentException("Page id is required.", nameof(id));

        var page = new DynamicPage
        {
            Id = id,
            Title = title.Trim(),
            Slug = NormalizeSlug(slug),
            Status = status,
            Draft = draft.Clone(),
            Live = live?.Clone(),
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc,
            PublishedAtUtc = publishedAtUtc,
            LatestRevisionNumber = latestRevisionNumber,
            _draftDirtySincePublish = draftDirtySincePublish
        };

        if (revisions is not null)
            page._revisions.AddRange(revisions.OrderBy(r => r.Number));

        return page;
    }

    /// <summary>Draft kaydı — canlıyı değiştirmez; Status’u Published yapmaz.</summary>
    public void SaveDraft(string title, string slug, PageCanvas canvas, DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(canvas);
        EnsureNotArchived();

        Title = title.Trim();
        Slug = NormalizeSlug(slug);
        Draft = canvas.Clone();
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;

        if (Status == PagePublicationStatus.Published)
            _draftDirtySincePublish = true;
    }

    /// <summary>Draft’ı live’a yükseltir; revision üretir. Save ile karıştırılmaz.</summary>
    public PageRevision Publish(string? note = null, DateTimeOffset? utcNow = null)
    {
        EnsureNotArchived();

        var now = utcNow ?? DateTimeOffset.UtcNow;
        Live = Draft.Clone();
        Status = PagePublicationStatus.Published;
        PublishedAtUtc = now;
        UpdatedAtUtc = now;
        _draftDirtySincePublish = false;
        LatestRevisionNumber++;

        var revision = new PageRevision
        {
            PageId = Id,
            Number = LatestRevisionNumber,
            Title = Title,
            Slug = Slug,
            Snapshot = Live.Clone(),
            CreatedAtUtc = now,
            Note = note
        };
        _revisions.Add(revision);
        return revision;
    }

    /// <summary>
    /// Yayın revision’ını draft’a geri yükler — Live/Status değişmez; yeni revision üretmez (Restore ≠ Publish).
    /// </summary>
    public void RestoreRevision(Guid revisionId, DateTimeOffset? utcNow = null)
    {
        EnsureNotArchived();
        var revision = _revisions.FirstOrDefault(r => r.Id == revisionId)
            ?? throw new KeyNotFoundException($"Revision '{revisionId}' was not found on page '{Id}'.");

        Title = revision.Title;
        Slug = revision.Slug;
        Draft = revision.Snapshot.Clone();
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;

        if (Status == PagePublicationStatus.Published)
            _draftDirtySincePublish = true;
    }

    /// <summary>Live’ı kaldırır; draft korunur. Status → Draft.</summary>
    public void Unpublish(DateTimeOffset? utcNow = null)
    {
        EnsureNotArchived();
        if (Status != PagePublicationStatus.Published)
            throw new InvalidOperationException("Only published pages can be unpublished.");

        Live = null;
        Status = PagePublicationStatus.Draft;
        PublishedAtUtc = null;
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
        _draftDirtySincePublish = false;
    }

    public void Archive(DateTimeOffset? utcNow = null)
    {
        if (Status == PagePublicationStatus.Archived)
            return;

        Status = PagePublicationStatus.Archived;
        UpdatedAtUtc = utcNow ?? DateTimeOffset.UtcNow;
    }

    private void EnsureNotArchived()
    {
        if (Status == PagePublicationStatus.Archived)
            throw new InvalidOperationException("Archived pages cannot be edited or published.");
    }

    private static string NormalizeSlug(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim().ToLowerInvariant().Replace(' ', '-');
    }
}
