namespace codeislife.Zest.Core.Admin.Help;

/// <summary>
/// DI ile Admin yardım katkısı — host shell veya Feature paketleri.
/// CT/sayfa yardımı Core layout’a gömülmez; contributor ile eklenir (Phase 8).
/// </summary>
public interface IZestAdminHelpContributor
{
    IReadOnlyList<ZestAdminHelpDocument> Contribute();
}
