namespace codeislife.Zest.Core.Admin.Help;

/// <summary>Admin bağlamsal yardım kataloğu — pageId + culture.</summary>
public interface IZestAdminHelpRegistry
{
    /// <summary>Tüm kayıtlı belgeler (katkı birleşimi).</summary>
    IReadOnlyList<ZestAdminHelpDocument> GetAll();

    /// <summary>
    /// Sayfa için belge — culture tam eşleşme → varsayılan <c>tr-TR</c> → aynı pageId herhangi culture.
    /// </summary>
    ZestAdminHelpDocument? Resolve(string pageId, string? cultureName);
}
