using codeislife.Zest.Core.Features;

namespace codeislife.Zest.Core.Admin;

/// <summary>Admin menü kataloğu — manifest + <see cref="IZestAdminMenuContributor"/>.</summary>
public sealed class ZestAdminMenuRegistry(
    IZestFeatureRegistry features,
    IEnumerable<IZestAdminMenuContributor> contributors) : IZestAdminMenuRegistry
{
    private readonly object _gate = new();
    private IReadOnlyList<ZestAdminMenuItem>? _cached;

    public IReadOnlyList<ZestAdminMenuItem> GetItems()
    {
        lock (_gate)
            return _cached ??= Build();
    }

    public IReadOnlyList<ZestAdminMenuItem> GetItemsFor(Func<string, bool>? hasPermission)
    {
        var items = GetItems();
        if (hasPermission is null)
            return items;

        return items
            .Where(i => string.IsNullOrWhiteSpace(i.Permission) || hasPermission(i.Permission!))
            .ToArray();
    }

    public IReadOnlyList<ZestAdminMenuNode> GetTreeFor(Func<string, bool>? hasPermission) =>
        ZestAdminMenuTree.Build(GetItemsFor(hasPermission));

    private IReadOnlyList<ZestAdminMenuItem> Build()
    {
        var byId = new Dictionary<string, ZestAdminMenuItem>(StringComparer.OrdinalIgnoreCase);

        foreach (var feature in features.Features)
        {
            foreach (var item in feature.Manifest.AdminMenu ?? [])
                Upsert(byId, item);
        }

        foreach (var contributor in contributors)
        {
            foreach (var item in contributor.Contribute())
                Upsert(byId, item);
        }

        return byId.Values
            .OrderBy(i => SectionRank(i.Section))
            .ThenBy(i => i.Order)
            .ThenBy(i => i.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static void Upsert(IDictionary<string, ZestAdminMenuItem> byId, ZestAdminMenuItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Id))
            return;
        byId[item.Id] = item;
    }

    private static int SectionRank(string? section) =>
        string.Equals(section, ZestAdminMenuSections.Settings, StringComparison.OrdinalIgnoreCase)
            ? 100
            : 0;
}
