using codeislife.Zest.Core.Localization;

namespace codeislife.Zest.Infrastructure.Localization;

/// <summary>
/// Stub kültür kataloğu — <c>tr-TR</c> varsayılan + <c>en-US</c>; kaynak/marketplace yok.
/// </summary>
public sealed class StubZestCultureCatalog : IZestCultureCatalog
{
    private readonly IReadOnlyList<ZestCultureInfo> _cultures;
    private readonly Dictionary<string, ZestCultureInfo> _byName;

    public StubZestCultureCatalog()
    {
        _cultures =
        [
            new ZestCultureInfo("tr-TR", "Türkçe", isUiCulture: true, isContentCulture: true),
            new ZestCultureInfo("en-US", "English (United States)", isUiCulture: true, isContentCulture: true)
        ];

        _byName = new Dictionary<string, ZestCultureInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var culture in _cultures)
            _byName[culture.Name] = culture;

        DefaultCulture = _cultures[0];
    }

    public IReadOnlyList<ZestCultureInfo> Cultures => _cultures;

    public ZestCultureInfo DefaultCulture { get; }

    public ZestCultureInfo? Find(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var normalized = ZestCultureInfo.Normalize(name);
        if (_byName.TryGetValue(normalized, out var exact))
            return exact;

        // en → en-US gibi dil öneki
        var prefix = normalized.Split('-', 2)[0];
        return _cultures.FirstOrDefault(c =>
            c.Name.StartsWith(prefix + "-", StringComparison.OrdinalIgnoreCase)
            || c.Name.Equals(prefix, StringComparison.OrdinalIgnoreCase));
    }
}
