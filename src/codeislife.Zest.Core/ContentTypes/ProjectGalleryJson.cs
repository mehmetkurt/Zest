using System.Text.Json;

namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// Proje galeri JSON — <c>gallery-json</c> CT alanı + <c>project-gallery</c> item şekli.
/// </summary>
public static class ProjectGalleryJson
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyList<ProjectGalleryItem> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            var items = JsonSerializer.Deserialize<List<ProjectGalleryItemDto>>(json, JsonOptions) ?? [];
            return items
                .Where(i => !string.IsNullOrWhiteSpace(i.Title)
                            || !string.IsNullOrWhiteSpace(i.ImageSrc)
                            || !string.IsNullOrWhiteSpace(i.Src))
                .Select(i => new ProjectGalleryItem(
                    string.IsNullOrWhiteSpace(i.Title) ? string.Empty : i.Title.Trim(),
                    i.Caption?.Trim() ?? string.Empty,
                    FirstNonEmpty(i.ImageSrc, i.Src) ?? string.Empty,
                    FirstNonEmpty(i.ImageAlt, i.Alt, i.Title) ?? string.Empty,
                    i.Href?.Trim() ?? string.Empty))
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return null;
    }

    private sealed class ProjectGalleryItemDto
    {
        public string? Title { get; set; }
        public string? Caption { get; set; }
        public string? ImageSrc { get; set; }
        public string? ImageAlt { get; set; }
        public string? Src { get; set; }
        public string? Alt { get; set; }
        public string? Href { get; set; }
    }
}

/// <summary>Proje galeri satırı — Public detay + project-gallery widget.</summary>
public readonly record struct ProjectGalleryItem(
    string Title,
    string Caption,
    string ImageSrc,
    string ImageAlt,
    string Href);
