using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Domain.Contents;

namespace codeislife.Zest.Modules.Contents.Mapping;

internal static class PageCanvasMapper
{
    public static PageCanvas ToDomain(IReadOnlyList<CanvasRow> rows)
    {
        var canvas = new PageCanvas();
        foreach (var row in rows)
            canvas.Rows.Add(ToDomain(row));
        return canvas;
    }

    public static List<CanvasRow> ToDocument(PageCanvas canvas)
        => canvas.Rows.Select(ToDocument).ToList();

    public static DynamicPageDocument ToDocument(DynamicPage page, bool includeLive = true)
        => new()
        {
            Id = page.Id,
            Title = page.Title,
            Slug = page.Slug,
            Status = page.Status,
            HasUnpublishedChanges = page.HasUnpublishedChanges,
            DraftRows = ToDocument(page.Draft),
            LiveRows = includeLive && page.Live is not null ? ToDocument(page.Live) : null,
            LatestRevisionNumber = page.LatestRevisionNumber,
            CreatedAtUtc = page.CreatedAtUtc,
            UpdatedAtUtc = page.UpdatedAtUtc,
            PublishedAtUtc = page.PublishedAtUtc
        };

    public static PageRevisionDocument ToDocument(PageRevision revision)
        => new()
        {
            Id = revision.Id,
            PageId = revision.PageId,
            Number = revision.Number,
            Title = revision.Title,
            Slug = revision.Slug,
            Rows = ToDocument(revision.Snapshot),
            CreatedAtUtc = revision.CreatedAtUtc,
            Note = revision.Note
        };

    private static PageRow ToDomain(CanvasRow row)
    {
        var domain = new PageRow
        {
            Id = row.Id,
            Gap = NormalizeToken(row.Gap),
            Visibility = NormalizeToken(row.Visibility),
            Background = NormalizeCss(row.Background),
            Padding = NormalizeToken(row.Padding),
            Align = NormalizeToken(row.Align)
        };
        foreach (var cell in row.Cells)
            domain.Cells.Add(ToDomain(cell));
        return domain;
    }

    private static PageCell ToDomain(CanvasCell cell)
    {
        var domain = new PageCell
        {
            Id = cell.Id,
            Span = cell.Span,
            Align = NormalizeToken(cell.Align)
        };
        foreach (var widget in cell.Widgets)
            domain.Widgets.Add(ToDomain(widget));
        return domain;
    }

    private static PageWidget ToDomain(CanvasWidget widget)
    {
        var domain = new PageWidget
        {
            Id = widget.Id,
            Type = widget.Type,
            ConfigJson = widget.ConfigJson
        };
        if (widget.NestedRows is { Count: > 0 })
        {
            foreach (var nested in widget.NestedRows)
                domain.NestedRows.Add(ToDomain(nested));
        }

        return domain;
    }

    private static CanvasRow ToDocument(PageRow row)
        => new()
        {
            Id = row.Id,
            Gap = row.Gap,
            Visibility = row.Visibility,
            Background = row.Background,
            Padding = row.Padding,
            Align = row.Align,
            Cells = row.Cells.Select(ToDocument).ToList()
        };

    private static CanvasCell ToDocument(PageCell cell)
        => new()
        {
            Id = cell.Id,
            Span = cell.Span,
            Align = cell.Align,
            Widgets = cell.Widgets.Select(ToDocument).ToList()
        };

    private static string? NormalizeToken(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        return value.Trim();
    }

    private static string? NormalizeCss(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        // Inline style enjeksiyonunu sınırla — ; { } yasak.
        var t = value.Trim();
        if (t.Contains(';', StringComparison.Ordinal)
            || t.Contains('{', StringComparison.Ordinal)
            || t.Contains('}', StringComparison.Ordinal)
            || t.Contains('<', StringComparison.Ordinal))
            return null;
        return t;
    }

    private static CanvasWidget ToDocument(PageWidget widget)
        => new()
        {
            Id = widget.Id,
            Type = widget.Type,
            ConfigJson = widget.ConfigJson,
            NestedRows = widget.NestedRows.Count == 0
                ? null
                : widget.NestedRows.Select(ToDocument).ToList()
        };
}
