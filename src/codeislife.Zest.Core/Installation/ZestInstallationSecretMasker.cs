using System.Text.RegularExpressions;

namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation export için secret maskeleme (CS şifreleri, seed, SetupSecret).
/// </summary>
public static partial class ZestInstallationSecretMasker
{
    public const string Mask = "***";

    /// <summary>Connection string içindeki Password/Pwd/userinfo gizli alanlarını maskeler.</summary>
    public static string? MaskConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return connectionString;

        var value = connectionString.Trim();

        // mongodb://user:pass@host → mongodb://user:***@host
        value = MongoUserInfo().Replace(value, "${scheme}${user}:***@");

        // Password=… / Pwd=… (Npgsql, Sqlite auth, vb.)
        value = KeyValueSecret().Replace(value, "${key}=***");

        return value;
    }

    /// <summary>Boş olmayan secret → <see cref="Mask"/>; boş/whitespace → <c>null</c>.</summary>
    public static string? MaskSecret(string? secret)
    {
        if (string.IsNullOrWhiteSpace(secret))
            return null;
        return Mask;
    }

    /// <summary>
    /// Provider değişince operatör uyarısı (data migration tooling yok).
    /// Aynı / boş → null.
    /// </summary>
    public static string? ProviderChangeWarning(string? currentProvider, string? nextProvider)
    {
        if (string.IsNullOrWhiteSpace(currentProvider) || string.IsNullOrWhiteSpace(nextProvider))
            return null;

        if (string.Equals(currentProvider.Trim(), nextProvider.Trim(), StringComparison.OrdinalIgnoreCase))
            return null;

        return
            $"Persistence Provider değişiyor: {currentProvider.Trim()} → {nextProvider.Trim()}. " +
            "Otomatik data migration tooling yok — mevcut CMS verisi taşınmaz; yeni kurulum varsayımı.";
    }

    [GeneratedRegex(
        @"(?<scheme>mongodb(?:\+srv)?://)(?<user>[^:/@]+):([^@/]+)@",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MongoUserInfo();

    [GeneratedRegex(
        @"(?<key>(?:Password|Pwd|ClientSecret|SeedAdminPassword|SeedEditorPassword))\s*=\s*[^;]*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex KeyValueSecret();
}
