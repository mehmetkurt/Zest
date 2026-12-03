namespace codeislife.Zest.Core.Localization;

/// <summary>
/// Desteklenen kültür tanımı — UI çevirisi ≠ içerik yerelleştirme alanları ayrı tutulur.
/// </summary>
public sealed class ZestCultureInfo
{
    public ZestCultureInfo(
        string name,
        string displayName,
        bool isUiCulture = true,
        bool isContentCulture = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        Name = Normalize(name);
        DisplayName = displayName.Trim();
        IsUiCulture = isUiCulture;
        IsContentCulture = isContentCulture;
    }

    /// <summary>BCP-47 kültür adı (ör. <c>tr-TR</c>).</summary>
    public string Name { get; }

    public string DisplayName { get; }

    /// <summary>Admin / shell UI çevirisi için kullanılabilir mi?</summary>
    public bool IsUiCulture { get; }

    /// <summary>İçerik yerelleştirme (culture satırı / association) için kullanılabilir mi?</summary>
    public bool IsContentCulture { get; }

    public static string Normalize(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim().Replace('_', '-');
    }
}
