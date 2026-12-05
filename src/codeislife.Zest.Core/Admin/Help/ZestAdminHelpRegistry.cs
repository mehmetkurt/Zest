namespace codeislife.Zest.Core.Admin.Help;

/// <summary>Admin yardım kataloğu — <see cref="IZestAdminHelpContributor"/> birleşimi.</summary>
public sealed class ZestAdminHelpRegistry(
    IEnumerable<IZestAdminHelpContributor> contributors) : IZestAdminHelpRegistry
{
    public const string DefaultCulture = "tr-TR";

    private readonly object _gate = new();
    private IReadOnlyList<ZestAdminHelpDocument>? _cached;

    public IReadOnlyList<ZestAdminHelpDocument> GetAll()
    {
        lock (_gate)
            return _cached ??= Build();
    }

    public ZestAdminHelpDocument? Resolve(string pageId, string? cultureName)
    {
        if (string.IsNullOrWhiteSpace(pageId))
            return null;

        var docs = GetAll()
            .Where(d => string.Equals(d.PageId, pageId, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (docs.Length == 0)
            return null;

        var culture = NormalizeCulture(cultureName);
        var exact = docs.FirstOrDefault(d =>
            string.Equals(NormalizeCulture(d.Culture), culture, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact;

        var fallback = docs.FirstOrDefault(d =>
            string.Equals(NormalizeCulture(d.Culture), DefaultCulture, StringComparison.OrdinalIgnoreCase));
        return fallback ?? docs[0];
    }

    private IReadOnlyList<ZestAdminHelpDocument> Build()
    {
        var list = new List<ZestAdminHelpDocument>();
        foreach (var contributor in contributors)
        {
            foreach (var doc in contributor.Contribute())
            {
                if (string.IsNullOrWhiteSpace(doc.PageId) || string.IsNullOrWhiteSpace(doc.Culture))
                    continue;
                list.Add(doc);
            }
        }

        return list
            .OrderBy(d => d.PageId, StringComparer.OrdinalIgnoreCase)
            .ThenBy(d => d.Culture, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string NormalizeCulture(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return DefaultCulture;
        return name.Trim();
    }
}
