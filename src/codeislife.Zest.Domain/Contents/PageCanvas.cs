namespace codeislife.Zest.Domain.Contents;

/// <summary>Canvas gövdesi: Row → Cell → Widget (+ nest).</summary>
public sealed class PageCanvas
{
    public List<PageRow> Rows { get; } = [];

    public PageCanvas Clone()
    {
        var clone = new PageCanvas();
        foreach (var row in Rows)
            clone.Rows.Add(row.Clone());
        return clone;
    }
}

/// <summary>Canvas satırı.</summary>
public sealed class PageRow
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public List<PageCell> Cells { get; } = [];

    /// <summary>Hücreler arası boşluk token’ı (none|sm|md|lg).</summary>
    public string? Gap { get; set; }

    /// <summary>visible|hidden — gizli satır Public’te gizlenir.</summary>
    public string? Visibility { get; set; }

    /// <summary>Arka plan rengi (#hex veya CSS değeri).</summary>
    public string? Background { get; set; }

    /// <summary>Dikey padding token’ı (none|sm|md|lg).</summary>
    public string? Padding { get; set; }

    /// <summary>İçerik hizası (left|center|right).</summary>
    public string? Align { get; set; }

    public PageRow Clone()
    {
        var clone = new PageRow
        {
            Id = Id,
            Gap = Gap,
            Visibility = Visibility,
            Background = Background,
            Padding = Padding,
            Align = Align
        };
        foreach (var cell in Cells)
            clone.Cells.Add(cell.Clone());
        return clone;
    }
}

/// <summary>Canvas hücresi (kolon / span).</summary>
public sealed class PageCell
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int Span { get; set; } = 12;
    public List<PageWidget> Widgets { get; } = [];

    /// <summary>Hücre içerik hizası (left|center|right).</summary>
    public string? Align { get; set; }

    public PageCell Clone()
    {
        var clone = new PageCell { Id = Id, Span = Span, Align = Align };
        foreach (var widget in Widgets)
            clone.Widgets.Add(widget.Clone());
        return clone;
    }
}

/// <summary>Canvas widget örneği.</summary>
public sealed class PageWidget
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public required string Type { get; set; }
    public string? ConfigJson { get; set; }
    public List<PageRow> NestedRows { get; } = [];

    public PageWidget Clone()
    {
        var clone = new PageWidget
        {
            Id = Id,
            Type = Type,
            ConfigJson = ConfigJson
        };
        foreach (var row in NestedRows)
            clone.NestedRows.Add(row.Clone());
        return clone;
    }
}
