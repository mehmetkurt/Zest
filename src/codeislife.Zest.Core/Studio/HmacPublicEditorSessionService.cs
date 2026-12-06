using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using codeislife.Zest.Core.Canvas;

namespace codeislife.Zest.Core.Studio;

/// <summary>
/// HMAC-SHA256 public editör oturumu — PreviewToken ile aynı imza anahtarını paylaşır.
/// Biçim: <c>pe1.{scopeB64}.{expUnix}.{sigB64}</c>.
/// </summary>
public sealed class HmacPublicEditorSessionService : IPublicEditorSessionService
{
    public const string VersionPrefix = "pe1";

    private readonly byte[] _key;
    private readonly TimeSpan _lifetime;

    public HmacPublicEditorSessionService(PreviewTokenOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var key = string.IsNullOrWhiteSpace(options.SigningKey)
            ? "zest-dev-preview-signing-key-change-me"
            : options.SigningKey.Trim();
        _key = Encoding.UTF8.GetBytes(key);
        // Public browse oturumu preview’dan uzun olabilir (varsayılan 8 saat üst sınır).
        var minutes = Math.Clamp(options.LifetimeMinutes <= 0 ? 30 : options.LifetimeMinutes * 16, 30, 480);
        _lifetime = TimeSpan.FromMinutes(minutes);
    }

    public string Issue(string scope = IPublicEditorSessionService.SessionScope, DateTimeOffset? utcNow = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        var now = utcNow ?? DateTimeOffset.UtcNow;
        var expires = now.ToUniversalTime().Add(_lifetime);
        var expUnix = expires.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var scopeTrim = scope.Trim();
        var scopePart = ToBase64Url(Encoding.UTF8.GetBytes(scopeTrim));
        var sig = Sign(scopeTrim, expUnix);
        return string.Join('.', VersionPrefix, scopePart, expUnix, sig);
    }

    public bool TryValidate(string token, out PublicEditorSessionPayload? payload, DateTimeOffset? utcNow = null)
    {
        payload = null;
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var parts = token.Trim().Split('.', StringSplitOptions.None);
        if (parts.Length != 4)
            return false;
        if (!string.Equals(parts[0], VersionPrefix, StringComparison.Ordinal))
            return false;

        string scope;
        try
        {
            scope = Encoding.UTF8.GetString(FromBase64Url(parts[1]));
        }
        catch (FormatException)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(scope))
            return false;

        var expUnix = parts[2];
        if (!long.TryParse(expUnix, NumberStyles.None, CultureInfo.InvariantCulture, out var expSeconds))
            return false;

        var providedSig = parts[3];
        var expectedSig = Sign(scope, expUnix);
        if (!FixedTimeEquals(providedSig, expectedSig))
            return false;

        var expires = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
        var now = (utcNow ?? DateTimeOffset.UtcNow).ToUniversalTime();
        if (expires <= now)
            return false;

        payload = new PublicEditorSessionPayload(scope, expires);
        return true;
    }

    private string Sign(string scope, string expUnix)
    {
        var message = Encoding.UTF8.GetBytes($"{VersionPrefix}\n{scope}\n{expUnix}");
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
