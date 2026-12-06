using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// <c>zest.widget.json</c> okuyucu — gömülü (EmbeddedResource) veya dosya akışı.
/// </summary>
public static class ZestWidgetManifestLoader
{
    public const string ManifestFileName = "zest.widget.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static ZestWidgetManifest Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var manifest = JsonSerializer.Deserialize<ZestWidgetManifest>(json, JsonOptions)
            ?? throw new InvalidOperationException("zest.widget.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    public static ZestWidgetManifest LoadFromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var manifest = JsonSerializer.Deserialize<ZestWidgetManifest>(stream, JsonOptions)
            ?? throw new InvalidOperationException("zest.widget.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    /// <summary>
    /// Assembly’ye gömülü <c>zest.widget.json</c> kaynağını yükler.
    /// </summary>
    public static ZestWidgetManifest LoadFromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(ManifestFileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            throw new InvalidOperationException(
                $"Embedded '{ManifestFileName}' bulunamadı: {assembly.GetName().Name}. " +
                "csproj içinde EmbeddedResource olarak işaretleyin.");
        }

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Manifest stream açılamadı: {resourceName}");
        return LoadFromStream(stream);
    }

    private static void Validate(ZestWidgetManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Id))
            throw new InvalidOperationException("zest.widget.json: 'id' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Version))
            throw new InvalidOperationException("zest.widget.json: 'version' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Label))
            throw new InvalidOperationException("zest.widget.json: 'label' zorunlu.");

        foreach (var field in manifest.Fields)
        {
            if (string.IsNullOrWhiteSpace(field.Key))
                throw new InvalidOperationException("zest.widget.json: field 'key' zorunlu.");
            if (string.IsNullOrWhiteSpace(field.Label))
                throw new InvalidOperationException("zest.widget.json: field 'label' zorunlu.");
        }

        foreach (var asset in manifest.Assets)
        {
            if (string.IsNullOrWhiteSpace(asset.Path))
                throw new InvalidOperationException("zest.widget.json: asset 'path' zorunlu.");
        }
    }
}
