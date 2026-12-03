using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// HMAC-SHA256 imzalı kısa ömürlü preview token.
/// Biçim: <c>v1.{pageIdB64}.{expUnix}.{sigB64}</c> (URL-safe base64).
/// </summary>
public sealed class HmacPreviewDraftTokenService : IPreviewDraftTokenService
{
    public const string VersionPrefix = "v1";

    private readonly byte[] _key;
    private readonly TimeSpan _lifetime;

    public HmacPreviewDraftTokenService(PreviewTokenOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var key = string.IsNullOrWhiteSpace(options.SigningKey)
            ? "zest-dev-preview-signing-key-change-me"
            : options.SigningKey.Trim();
        _key = Encoding.UTF8.GetBytes(key);
        _lifetime = options.Lifetime;
    }

    public HmacPreviewDraftTokenService(string signingKey, TimeSpan lifetime)
        : this(new PreviewTokenOptions
        {
            SigningKey = signingKey,
            LifetimeMinutes = Math.Max(1, (int)Math.Ceiling(lifetime.TotalMinutes))
        })
    {
    }

    public string Issue(string pageId, DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pageId);
        var now = utcNow ?? DateTimeOffset.UtcNow;
        var expires = now.ToUniversalTime().Add(_lifetime);
        var expUnix = expires.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var pagePart = ToBase64Url(Encoding.UTF8.GetBytes(pageId.Trim()));
        var sig = Sign(pageId.Trim(), expUnix);
        return string.Join('.', VersionPrefix, pagePart, expUnix, sig);
    }

    public bool TryValidate(string token, out PreviewTokenPayload? payload, DateTimeOffset? utcNow = null)
    {
        payload = null;
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var parts = token.Trim().Split('.', StringSplitOptions.None);
        if (parts.Length != 4)
            return false;
        if (!string.Equals(parts[0], VersionPrefix, StringComparison.Ordinal))
            return false;

        string pageId;
        try
        {
            pageId = Encoding.UTF8.GetString(FromBase64Url(parts[1]));
        }
        catch (FormatException)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(pageId))
            return false;

        var expUnix = parts[2];
        if (!long.TryParse(expUnix, NumberStyles.None, CultureInfo.InvariantCulture, out var expSeconds))
            return false;

        var providedSig = parts[3];
        var expectedSig = Sign(pageId, expUnix);
        if (!FixedTimeEquals(providedSig, expectedSig))
            return false;

        var expires = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
        var now = (utcNow ?? DateTimeOffset.UtcNow).ToUniversalTime();
        if (expires <= now)
            return false;

        payload = new PreviewTokenPayload(pageId, expires);
        return true;
    }

    public PreviewTokenPayload? ValidateForPage(string token, string expectedPageId, DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedPageId);
        if (!TryValidate(token, out var payload, utcNow) || payload is null)
            return null;

        return string.Equals(payload.PageId, expectedPageId.Trim(), StringComparison.Ordinal)
            ? payload
            : null;
    }

    private string Sign(string pageId, string expUnix)
    {
        var message = Encoding.UTF8.GetBytes($"{VersionPrefix}\n{pageId}\n{expUnix}");
        var hash = HMACSHA256.HashData(_key, message);
        return ToBase64Url(hash);
    }

    private static string ToBase64Url(ReadOnlySpan<byte> bytes)
        => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] FromBase64Url(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }

        return Convert.FromBase64String(padded);
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        var left = Encoding.UTF8.GetBytes(a);
        var right = Encoding.UTF8.GetBytes(b);
        if (left.Length != right.Length)
            return false;
        return CryptographicOperations.FixedTimeEquals(left, right);
    }
}

