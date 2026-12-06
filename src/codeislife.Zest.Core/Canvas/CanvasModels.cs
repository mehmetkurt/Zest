namespace codeislife.Zest.Core.Canvas;

/// <summary>Sayfa yayın durumu (draft ≠ live).</summary>
public enum PagePublicationStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

/// <summary>Canvas satırı.</summary>
public sealed class CanvasRow
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public List<CanvasCell> Cells { get; set; } = [];

    /// <summary>Hücreler arası boşluk token’ı (none|sm|md|lg).</summary>
    public string? Gap { get; set; }

    /// <summary>visible|hidden — gizli satır canvas’ta soluk gösterilir.</summary>
    public string? Visibility { get; set; }

    /// <summary>Arka plan rengi (#hex veya CSS değeri).</summary>
    public string? Background { get; set; }

    /// <summary>Dikey padding token’ı (none|sm|md|lg).</summary>
    public string? Padding { get; set; }

    /// <summary>İçerik hizası (left|center|right).</summary>
    public string? Align { get; set; }
}

/// <summary>Canvas hücresi (kolon / span).</summary>
public sealed class CanvasCell
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int Span { get; set; } = 12;
    public List<CanvasWidget> Widgets { get; set; } = [];

    /// <summary>Hücre içerik hizası (left|center|right).</summary>
    public string? Align { get; set; }
}

/// <summary>Canvas widget örneği.</summary>
public sealed class CanvasWidget
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public required string Type { get; set; }
    public string? ConfigJson { get; set; }
    public List<CanvasRow>? NestedRows { get; set; }
}

/// <summary>
/// Dinamik sayfa belge DTO’su — draft ve live gövdeler ayrı (Save ≠ Publish).
/// </summary>
public sealed class DynamicPageDocument
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public PagePublicationStatus Status { get; set; } = PagePublicationStatus.Draft;
    public bool HasUnpublishedChanges { get; set; }
    public List<CanvasRow> DraftRows { get; set; } = [];
    public List<CanvasRow>? LiveRows { get; set; }
    public int LatestRevisionNumber { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }

    /// <summary>Geriye uyum: draft satırlarına erişim.</summary>
    public List<CanvasRow> Rows
    {
        get => DraftRows;
        set => DraftRows = value;
    }
}

/// <summary>Yayın revision DTO’su.</summary>
public sealed class PageRevisionDocument
{
    public Guid Id { get; set; }
    public Guid PageId { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public List<CanvasRow> Rows { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string? Note { get; set; }
}
