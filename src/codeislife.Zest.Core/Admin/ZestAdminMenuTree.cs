namespace codeislife.Zest.Core.Admin;

/// <summary>
/// Düz menü listesini <see cref="ZestAdminMenuItem.ParentId"/> ile ağaca çevirir.
/// Döngü / eksik parent → kök (defensive).
/// </summary>
public static class ZestAdminMenuTree
{
    public static IReadOnlyList<ZestAdminMenuNode> Build(IEnumerable<ZestAdminMenuItem> items)
    {
        var list = items.ToArray();
        var byId = new Dictionary<string, ZestAdminMenuItem>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in list)
        {
            if (string.IsNullOrWhiteSpace(item.Id))
                continue;
            byId[item.Id] = item;
        }

        var children = new Dictionary<string, List<ZestAdminMenuItem>>(StringComparer.OrdinalIgnoreCase);
        var roots = new List<ZestAdminMenuItem>();

        foreach (var item in list)
        {
            if (string.IsNullOrWhiteSpace(item.Id))
                continue;

            var parentId = item.ParentId?.Trim();
            if (string.IsNullOrWhiteSpace(parentId)
                || !byId.ContainsKey(parentId)
                || string.Equals(parentId, item.Id, StringComparison.OrdinalIgnoreCase)
                || IsAncestorOf(byId, parentId, item.Id))
            {
                roots.Add(item);
                continue;
            }

            if (!children.TryGetValue(parentId, out var bucket))
            {
                bucket = [];
                children[parentId] = bucket;
            }

            bucket.Add(item);
        }

        return roots
            .OrderBy(i => SectionRank(i.Section))
            .ThenBy(i => i.Order)
            .ThenBy(i => i.Id, StringComparer.OrdinalIgnoreCase)
            .Select(i => ToNode(i, children, new HashSet<string>(StringComparer.OrdinalIgnoreCase)))
            .ToArray();
    }

    /// <summary>
    /// Dashboard / shortcut yüzeyleri — href’li yaprak + kök linkler (Dashboard kendisi hariç).
    /// </summary>
    public static IReadOnlyList<ZestAdminMenuItem> FlattenLinked(
        IEnumerable<ZestAdminMenuItem> items,
        string? excludeNavKey = "dashboard")
    {
        return items
            .Where(i => i.HasHref)
            .Where(i => string.IsNullOrWhiteSpace(excludeNavKey)
                || !string.Equals(i.NavKey, excludeNavKey, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => SectionRank(i.Section))
            .ThenBy(i => i.Order)
            .ThenBy(i => i.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static ZestAdminMenuNode ToNode(
        ZestAdminMenuItem item,
        IReadOnlyDictionary<string, List<ZestAdminMenuItem>> children,
        HashSet<string> trail)
    {
        if (!trail.Add(item.Id))
            return new ZestAdminMenuNode { Item = item, Children = [] };

        IReadOnlyList<ZestAdminMenuNode> kids = [];
        if (children.TryGetValue(item.Id, out var raw))
        {
            kids = raw
                .OrderBy(c => c.Order)
                .ThenBy(c => c.Id, StringComparer.OrdinalIgnoreCase)
                .Select(c => ToNode(c, children, trail))
                .ToArray();
        }

        trail.Remove(item.Id);
        return new ZestAdminMenuNode { Item = item, Children = kids };
    }

    /// <summary>
    /// <paramref name="candidateParentId"/>, <paramref name="nodeId"/>'nin atası mı?
    /// (child→parent yürüyüşü; döngü kırılır.)
    /// </summary>
    private static bool IsAncestorOf(
        IReadOnlyDictionary<string, ZestAdminMenuItem> byId,
        string candidateParentId,
        string nodeId)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { nodeId };
        var current = candidateParentId;
        while (!string.IsNullOrWhiteSpace(current))
        {
            if (!seen.Add(current))
                return true;
            if (!byId.TryGetValue(current, out var node))
                return false;
            current = node.ParentId?.Trim() ?? "";
        }

        return false;
    }

    private static int SectionRank(string? section) =>
        string.Equals(section, ZestAdminMenuSections.Settings, StringComparison.OrdinalIgnoreCase)
            ? 100
            : 0;
}
