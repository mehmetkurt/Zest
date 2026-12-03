using System.Text;
using System.Text.RegularExpressions;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Basit widget markup motoru — <c>{{token}}</c> yerleştirme.
/// Token değerleri çağıran tarafından HTML-encode edilmiş olmalıdır; ham HTML injection yok.
/// Koşullu blok / partial / Razor OUT (MVP dilim).
/// </summary>
public static partial class WidgetMarkupTemplateEngine
{
    /// <summary>
    /// Şablondaki <c>{{key}}</c> yer tutucularını <paramref name="tokens"/> ile değiştirir.
    /// Bilinmeyen anahtar → boş string.
    /// </summary>
    public static string Render(string template, IReadOnlyDictionary<string, string> tokens)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(tokens);

        return TokenRegex().Replace(template, match =>
        {
            var key = match.Groups[1].Value.Trim();
            if (key.Length == 0)
                return string.Empty;
            return tokens.TryGetValue(key, out var value) ? value ?? string.Empty : string.Empty;
        });
    }

    /// <summary>Token sözlüğüne encode edilmiş değer yazar (null → boş).</summary>
    public static void SetEncoded(
        IDictionary<string, string> tokens,
        string key,
        string? raw,
        Func<string, string> encode)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(encode);
        tokens[key] = encode(raw ?? string.Empty);
    }

    [GeneratedRegex(@"\{\{\s*([A-Za-z0-9_.-]+)\s*\}\}", RegexOptions.CultureInvariant)]
    private static partial Regex TokenRegex();
}
