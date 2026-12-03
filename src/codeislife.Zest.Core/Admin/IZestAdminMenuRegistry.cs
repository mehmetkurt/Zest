namespace codeislife.Zest.Core.Admin;

/// <summary>
/// Feature manifest + contributor menü katkılarını toplar; Admin shell render eder.
/// </summary>
public interface IZestAdminMenuRegistry
{
    /// <summary>Section + order sıralı, id ile tekilleştirilmiş tüm katkılar (düz).</summary>
    IReadOnlyList<ZestAdminMenuItem> GetItems();

    /// <summary>
    /// Kullanıcı capability’sine göre filtrelenmiş menü (düz).
    /// <paramref name="hasPermission"/> null → filtre yok (tümü).
    /// </summary>
    IReadOnlyList<ZestAdminMenuItem> GetItemsFor(Func<string, bool>? hasPermission);

    /// <summary>
    /// Permission filtreli + <see cref="ZestAdminMenuItem.ParentId"/> ağacı.
    /// </summary>
    IReadOnlyList<ZestAdminMenuNode> GetTreeFor(Func<string, bool>? hasPermission);
}
