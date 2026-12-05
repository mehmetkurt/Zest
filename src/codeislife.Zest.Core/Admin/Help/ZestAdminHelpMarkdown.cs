using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace codeislife.Zest.Core.Admin.Help;

/// <summary>
/// Yardım paneli için dar markdown → HTML.
/// Destek: paragraflar, tire listeleri, <c>**</c> kalın, satır içi <c>`kod`</c>. XSS: encode + güvenli etiketler.
/// </summary>
public static partial class ZestAdminHelpMarkdown
{
    public static string ToHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;

        var normalized = markdown.Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
        var blocks = normalized.Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var sb = new StringBuilder();

        foreach (var block in blocks)
        {
            var lines = block.Split('\n');
            if (lines.All(l => l.TrimStart().StartsWith('-')))
            {
                sb.Append("<ul>");
                foreach (var line in lines)
                {
                    var item = line.TrimStart();
                    if (item.StartsWith("- ", StringComparison.Ordinal))
                        item = item[2..];
                    else if (item.StartsWith('-'))
                        item = item[1..].TrimStart();
                    sb.Append("<li>").Append(Inline(item)).Append("</li>");
                }
                sb.Append("</ul>");
            }
            else
            {
                sb.Append("<p>").Append(Inline(string.Join(' ', lines.Select(l => l.Trim())))).Append("</p>");
            }
        }

        return sb.ToString();
    }

    private static string Inline(string text)
    {
        var encoded = WebUtility.HtmlEncode(text);
        encoded = CodeRegex().Replace(encoded, "<code>$1</code>");
        encoded = BoldRegex().Replace(encoded, "<strong>$1</strong>");
        return encoded;
    }

    [GeneratedRegex(@"\*\*(.+?)\*\*", RegexOptions.Singleline)]
    private static partial Regex BoldRegex();

    [GeneratedRegex(@"`([^`]+)`", RegexOptions.Singleline)]
    private static partial Regex CodeRegex();
}
