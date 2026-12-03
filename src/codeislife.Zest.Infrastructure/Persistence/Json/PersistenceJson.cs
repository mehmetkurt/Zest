using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;

namespace codeislife.Zest.Infrastructure.Persistence.Json;

internal static class PersistenceJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public static string SerializeCanvas(PageCanvas canvas)
        => JsonSerializer.Serialize(ToDto(canvas), Options);

    public static PageCanvas DeserializeCanvas(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new PageCanvas();

        var dto = JsonSerializer.Deserialize<CanvasDto>(json, Options) ?? new CanvasDto();
        return FromDto(dto);
    }

    public static string SerializeFields(IReadOnlyList<FormField> fields)
        => JsonSerializer.Serialize(fields.Select(ToDto).ToList(), Options);

    public static IReadOnlyList<FormField> DeserializeFields(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        var dtos = JsonSerializer.Deserialize<List<FormFieldDto>>(json, Options) ?? [];
        return dtos.Select(FromDto).ToList();
    }

    public static string SerializeValues(IReadOnlyDictionary<string, string> values)
        => JsonSerializer.Serialize(values, Options);

    public static IReadOnlyDictionary<string, string> DeserializeValues(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json, Options)
                   ?? new Dictionary<string, string>();
        return new Dictionary<string, string>(dict, StringComparer.OrdinalIgnoreCase);
    }

    public static string SerializeContentTypeCatalog(IReadOnlyList<ContentTypeField> fields)
        => JsonSerializer.Serialize(fields.Select(ToCatalogDto).ToList(), Options);

    public static IReadOnlyList<ContentTypeField> DeserializeContentTypeCatalog(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        var dtos = JsonSerializer.Deserialize<List<ContentTypeFieldDto>>(json, Options) ?? [];
        return dtos.Select(FromCatalogDto).ToList();
    }

    private static CanvasDto ToDto(PageCanvas canvas) => new()
    {
        Rows = canvas.Rows.Select(ToDto).ToList()
    };

    private static RowDto ToDto(PageRow row) => new()
    {
        Id = row.Id,
        Cells = row.Cells.Select(ToDto).ToList()
    };

    private static CellDto ToDto(PageCell cell) => new()
    {
        Id = cell.Id,
        Span = cell.Span,
        Widgets = cell.Widgets.Select(ToDto).ToList()
    };

    private static WidgetDto ToDto(PageWidget widget) => new()
    {
        Id = widget.Id,
        Type = widget.Type,
        ConfigJson = widget.ConfigJson,
        NestedRows = widget.NestedRows.Select(ToDto).ToList()
    };

    private static PageCanvas FromDto(CanvasDto dto)
    {
        var canvas = new PageCanvas();
        foreach (var row in dto.Rows ?? [])
            canvas.Rows.Add(FromDto(row));
        return canvas;
    }

    private static PageRow FromDto(RowDto dto)
    {
        var row = new PageRow { Id = string.IsNullOrWhiteSpace(dto.Id) ? Guid.NewGuid().ToString("N") : dto.Id };
        foreach (var cell in dto.Cells ?? [])
            row.Cells.Add(FromDto(cell));
        return row;
    }

    private static PageCell FromDto(CellDto dto)
    {
        var cell = new PageCell
        {
            Id = string.IsNullOrWhiteSpace(dto.Id) ? Guid.NewGuid().ToString("N") : dto.Id,
            Span = dto.Span <= 0 ? 12 : dto.Span
        };
        foreach (var widget in dto.Widgets ?? [])
            cell.Widgets.Add(FromDto(widget));
        return cell;
    }

    private static PageWidget FromDto(WidgetDto dto)
    {
        var widget = new PageWidget
        {
            Id = string.IsNullOrWhiteSpace(dto.Id) ? Guid.NewGuid().ToString("N") : dto.Id,
            Type = string.IsNullOrWhiteSpace(dto.Type) ? "text" : dto.Type,
            ConfigJson = dto.ConfigJson
        };
        foreach (var row in dto.NestedRows ?? [])
            widget.NestedRows.Add(FromDto(row));
        return widget;
    }

    private static FormFieldDto ToDto(FormField field) => new()
    {
        Key = field.Key,
        Label = field.Label,
        FieldType = field.FieldType.ToString(),
        Required = field.Required,
        Placeholder = field.Placeholder,
        Options = field.Options.ToList(),
        SortOrder = field.SortOrder
    };

    private static FormField FromDto(FormFieldDto dto)
    {
        if (!Enum.TryParse<FormFieldType>(dto.FieldType, ignoreCase: true, out var fieldType))
            fieldType = FormFieldType.Text;

        return FormField.Create(
            key: dto.Key,
            label: dto.Label,
            fieldType: fieldType,
            required: dto.Required,
            placeholder: dto.Placeholder,
            options: dto.Options,
            sortOrder: dto.SortOrder);
    }

    private sealed class CanvasDto
    {
        public List<RowDto>? Rows { get; set; }
    }

    private sealed class RowDto
    {
        public string? Id { get; set; }
        public List<CellDto>? Cells { get; set; }
    }

    private sealed class CellDto
    {
        public string? Id { get; set; }
        public int Span { get; set; } = 12;
        public List<WidgetDto>? Widgets { get; set; }
    }

    private sealed class WidgetDto
    {
        public string? Id { get; set; }
        public string? Type { get; set; }
        public string? ConfigJson { get; set; }
        public List<RowDto>? NestedRows { get; set; }
    }

    private sealed class FormFieldDto
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string FieldType { get; set; } = nameof(FormFieldType.Text);
        public bool Required { get; set; }
        public string? Placeholder { get; set; }
        public List<string>? Options { get; set; }
        public int SortOrder { get; set; }
    }

    private static ContentTypeFieldDto ToCatalogDto(ContentTypeField field) => new()
    {
        Key = field.Key,
        Label = field.Label,
        FieldKind = field.FieldKind.ToString(),
        Required = field.Required,
        SortOrder = field.SortOrder
    };

    private static ContentTypeField FromCatalogDto(ContentTypeFieldDto dto)
    {
        if (!Enum.TryParse<ContentTypeFieldKind>(dto.FieldKind, ignoreCase: true, out var fieldKind))
            fieldKind = ContentTypeFieldKind.Text;

        return ContentTypeField.Create(
            key: dto.Key,
            label: dto.Label,
            fieldKind: fieldKind,
            required: dto.Required,
            sortOrder: dto.SortOrder);
    }

    private sealed class ContentTypeFieldDto
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string FieldKind { get; set; } = nameof(ContentTypeFieldKind.Text);
        public bool Required { get; set; }
        public int SortOrder { get; set; }
    }
}
