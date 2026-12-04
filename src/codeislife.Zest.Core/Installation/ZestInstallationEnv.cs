namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation ile ilgili ortam değişkenleri.
/// </summary>
public static class ZestInstallationEnv
{
    /// <summary>
    /// Preconfigured kanıtı — <c>1</c> / <c>true</c> / <c>yes</c> → kurulum tamam sayılır.
    /// </summary>
    public const string Completed = "ZEST_INSTALLATION_COMPLETED";

    /// <summary>
    /// Env bayrağı “tamamlandı” mı?
    /// </summary>
    public static bool IsCompletedFlag(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var v = value.Trim();
        return v is "1"
            || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase)
            || string.Equals(v, "yes", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Process env’den okur.</summary>
    public static bool IsCompletedFromEnvironment()
        => IsCompletedFlag(Environment.GetEnvironmentVariable(Completed));
}
