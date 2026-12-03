namespace codeislife.Zest.Core.Admin;

/// <summary>
/// DI ile Admin menü katkısı — host shell veya dinamik paketler.
/// Statik girişler için tercih: <c>zest.module.json</c> <c>adminMenu</c>.
/// </summary>
public interface IZestAdminMenuContributor
{
    IReadOnlyList<ZestAdminMenuItem> Contribute();
}
