using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Assets;

/// <summary>
/// <c>assets[]</c> okuyucu — bilinmeyen <c>kind</c> satırlarını atlar (güvenli skip + trace).
/// Eksik <c>surface</c> → <see cref="ZestAssetSurface.Public"/>.
/// </summary>
public sealed class ZestAssetDocumentListConverter : JsonConverter<IReadOnlyList<ZestAssetDocument>>
{
    private static readonly Dictionary<string, ZestAssetKind> KindMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["css"] = ZestAssetKind.Css,
            ["js"] = ZestAssetKind.Js,
            ["image"] = ZestAssetKind.Image,
            ["font"] = ZestAssetKind.Font
        };

    private static readonly Dictionary<string, ZestAssetSurface> SurfaceMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ZestAssetSurface.Admin,
            ["public"] = ZestAssetSurface.Public,
            ["both"] = ZestAssetSurface.Both
        };

    public override IReadOnlyList<ZestAssetDocument> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("assets bir dizi olmalı.");

        var list = new List<ZestAssetDocument>();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
                break;

            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException("assets[] öğesi nesne olmalı.");

            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("kind", out var kindEl) || kindEl.ValueKind != JsonValueKind.String)
            {
                Trace.TraceWarning("Zest asset atlandı: 'kind' eksik veya geçersiz.");
                continue;
            }

            var kindRaw = kindEl.GetString();
            if (kindRaw is null || !KindMap.TryGetValue(kindRaw, out var kind))
            {
                Trace.TraceWarning($"Zest asset atlandı: bilinmeyen kind '{kindRaw}'.");
                continue;
            }

            if (!root.TryGetProperty("path", out var pathEl) || pathEl.ValueKind != JsonValueKind.String)
            {
                Trace.TraceWarning("Zest asset atlandı: 'path' eksik.");
                continue;
            }

            var path = pathEl.GetString();
            if (string.IsNullOrWhiteSpace(path))
            {
                Trace.TraceWarning("Zest asset atlandı: 'path' boş.");
                continue;
            }

            var surface = ZestAssetSurface.Public;
            if (root.TryGetProperty("surface", out var surfaceEl) && surfaceEl.ValueKind == JsonValueKind.String)
            {
                var surfaceRaw = surfaceEl.GetString();
                if (surfaceRaw is null || !SurfaceMap.TryGetValue(surfaceRaw, out surface))
                {
                    Trace.TraceWarning($"Zest asset atlandı: bilinmeyen surface '{surfaceRaw}'.");
                    continue;
                }
            }

            var order = 0;
            if (root.TryGetProperty("order", out var orderEl))
            {
                if (orderEl.ValueKind == JsonValueKind.Number && orderEl.TryGetInt32(out var oi))
                    order = oi;
                else if (orderEl.ValueKind == JsonValueKind.String &&
                         int.TryParse(orderEl.GetString(), out var os))
                    order = os;
            }

            list.Add(new ZestAssetDocument
            {
                Path = path,
                Kind = kind,
                Surface = surface,
                Order = order
            });
        }

        return list;
    }

    public override void Write(
        Utf8JsonWriter writer,
        IReadOnlyList<ZestAssetDocument> value,
        JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var asset in value)
        {
            writer.WriteStartObject();
            writer.WriteString("path", asset.Path);
            writer.WriteString("kind", ToCamel(asset.Kind.ToString()));
            writer.WriteString("surface", ToCamel(asset.Surface.ToString()));
            writer.WriteNumber("order", asset.Order);
            writer.WriteEndObject();
        }

        writer.WriteEndArray();
    }

    private static string ToCamel(string name) =>
        string.IsNullOrEmpty(name)
            ? name
            : char.ToLowerInvariant(name[0]) + name[1..];
}
