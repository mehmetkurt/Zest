namespace codeislife.Zest.Core.Admin;

/// <summary>Admin sidebar bölüm kimlikleri — grup başlığı için.</summary>
public static class ZestAdminMenuSections
{
    /// <summary>Ana menü (başlıksız).</summary>
    public const string Main = "main";

    /// <summary>Ayarlar grubu.</summary>
    public const string Settings = "settings";

    public static string? GetGroupLabel(string? section) =>
        string.Equals(section, Settings, StringComparison.OrdinalIgnoreCase)
            ? "Ayarlar"
            : null;
}
