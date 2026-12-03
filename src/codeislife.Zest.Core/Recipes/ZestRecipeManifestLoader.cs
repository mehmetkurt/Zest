using System.Reflection;
using System.Text.Json;

namespace codeislife.Zest.Core.Recipes;

/// <summary><c>*.zest.json</c> recipe okuyucu — gömülü veya dosya.</summary>
public static class ZestRecipeManifestLoader
{
    public const string FileSuffix = ".zest.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public static ZestRecipeManifest Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var manifest = JsonSerializer.Deserialize<ZestRecipeManifest>(json, JsonOptions)
            ?? throw new InvalidOperationException("Recipe deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    public static ZestRecipeManifest LoadFromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var manifest = JsonSerializer.Deserialize<ZestRecipeManifest>(stream, JsonOptions)
            ?? throw new InvalidOperationException("Recipe deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    public static ZestRecipeManifest LoadFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return LoadFromStream(stream);
    }

    /// <summary>
    /// Assembly’ye gömülü <c>*.zest.json</c> kaynaklarını yükler.
    /// </summary>
    public static IReadOnlyList<ZestRecipeManifest> LoadAllFromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var results = new List<ZestRecipeManifest>();
        foreach (var resourceName in assembly.GetManifestResourceNames()
                     .Where(n => n.EndsWith(FileSuffix, StringComparison.OrdinalIgnoreCase))
                     .OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
        {
            using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Recipe stream açılamadı: {resourceName}");
            results.Add(LoadFromStream(stream));
        }

        return results;
    }

    private static void Validate(ZestRecipeManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Name))
            throw new InvalidOperationException("Recipe: 'name' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Version))
            throw new InvalidOperationException("Recipe: 'version' zorunlu.");
        if (manifest.Steps is null)
            throw new InvalidOperationException("Recipe: 'steps' zorunlu (boş olabilir).");

        foreach (var step in manifest.Steps)
        {
            if (string.IsNullOrWhiteSpace(step.Name))
                throw new InvalidOperationException("Recipe step: 'name' zorunlu.");

            var kind = step.Name.Trim();
            if (kind.Equals("theme", StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrWhiteSpace(step.ThemeId))
            {
                throw new InvalidOperationException("Recipe theme step: 'themeId' zorunlu.");
            }

            if (kind.Equals("panes", StringComparison.OrdinalIgnoreCase))
            {
                if (step.Assignments is null || step.Assignments.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Recipe panes step: 'assignments' zorunlu (en az bir).");
                }

                foreach (var assignment in step.Assignments)
                {
                    if (string.IsNullOrWhiteSpace(assignment.ZoneId))
                        throw new InvalidOperationException("Recipe panes: 'zoneId' zorunlu.");
                    if (string.IsNullOrWhiteSpace(assignment.WidgetType))
                        throw new InvalidOperationException("Recipe panes: 'widgetType' zorunlu.");
                }
            }

            if (kind.Equals("content", StringComparison.OrdinalIgnoreCase))
            {
                var hasPages = step.Pages is { Count: > 0 };
                if (!step.EnsureHome && !hasPages)
                {
                    throw new InvalidOperationException(
                        "Recipe content step: 'ensureHome' veya 'pages' gerekli.");
                }

                if (step.Pages is not null)
                {
                    foreach (var page in step.Pages)
                    {
                        if (string.IsNullOrWhiteSpace(page.Slug))
                            throw new InvalidOperationException("Recipe content page: 'slug' zorunlu.");
                        if (string.IsNullOrWhiteSpace(page.Title))
                            throw new InvalidOperationException("Recipe content page: 'title' zorunlu.");
                        foreach (var widget in page.Widgets)
                        {
                            if (string.IsNullOrWhiteSpace(widget.Type))
                            {
                                throw new InvalidOperationException(
                                    "Recipe content widget: 'type' zorunlu.");
                            }
                        }
                    }
                }
            }
        }
    }
}
