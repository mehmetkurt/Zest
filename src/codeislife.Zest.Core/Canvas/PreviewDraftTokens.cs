using System.Security.Cryptography;
using System.Text;

namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// PreviewHub draft token üretimi. MVP: sayfa kimliğinden kararlı hash.
/// Sonraki faz: kısa ömürlü imzalı token.
/// </summary>
public static class PreviewDraftTokens
{
    public static string FromPageId(string pageId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pageId);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"zest-preview:{pageId}"));
        return Convert.ToHexString(bytes.AsSpan(0, 8)).ToLowerInvariant();
    }
}
