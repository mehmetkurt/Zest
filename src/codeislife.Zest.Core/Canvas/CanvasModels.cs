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
}

/// <summary>Canvas hücresi (kolon / span).</summary>
public sealed class CanvasCell
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int Span { get; set; } = 12;
    public List<CanvasWidget> Widgets { get; set; } = [];
}

/// <summary>Canvas widget örneği.</summary>
public sealed class CanvasWidget
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public required string Type { get; set; }
    public string? ConfigJson { get; set; }
    public List<CanvasRow>? NestedRows { get; set; }
}

/// <summary>Dinamik sayfa iskelet modeli (MVP sözleşme).</summary>
public sealed class DynamicPageDocument
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public PagePublicationStatus Status { get; set; } = PagePublicationStatus.Draft;
    public List<CanvasRow> Rows { get; set; } = [];
}
