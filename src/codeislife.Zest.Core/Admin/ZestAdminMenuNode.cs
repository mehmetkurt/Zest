namespace codeislife.Zest.Core.Admin;

/// <summary>
/// Nested Admin menü düğümü — düz <see cref="ZestAdminMenuItem"/> listesinden üretilir.
/// </summary>
public sealed class ZestAdminMenuNode
{
    public required ZestAdminMenuItem Item { get; init; }

    public IReadOnlyList<ZestAdminMenuNode> Children { get; init; } = [];

    /// <summary>Bu düğüm veya altındaki herhangi bir yaprak aktif mi?</summary>
    public bool IsActiveBranch(string? currentNav)
    {
        if (Item.IsActive(currentNav))
            return true;

        foreach (var child in Children)
        {
            if (child.IsActiveBranch(currentNav))
                return true;
        }

        return false;
    }
}
