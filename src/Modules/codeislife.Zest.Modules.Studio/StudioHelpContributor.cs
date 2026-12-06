using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.Studio;

/// <summary>Studio workspace bağlamsal yardım — <c>studio</c> PageId/NavKey.</summary>
public sealed class StudioHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        StudioTr(),
        StudioEn()
    ];

    private static ZestAdminHelpDocument StudioTr() => new()
    {
        PageId = "studio",
        Culture = "tr-TR",
        Title = "Studio nasıl kullanılır?",
        Summary = "Area tabanlı sayfa tasarımcısı. Save ≠ Publish. Feature yoksa düz designer fallback.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Area’lar",
                BodyMarkdown = """
                    Header / content / footer / pane bölgelerine geçiş yapın. Canvas gövde **content** Area’dadır;
                    header/footer/pane pane atamalarıyla köprülüdür (`/admin/panes`).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Özellikler",
                BodyMarkdown = """
                    Seçili satır, hücre veya widget sağ panelde şema-driven alanlarla düzenlenir.
                    Relation / Related alanlar katalog veya sayfa referansı seçer (model builder yok).
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument StudioEn() => new()
    {
        PageId = "studio",
        Culture = "en-US",
        Title = "How to use Studio?",
        Summary = "Area-based page designer. Save ≠ Publish. Flat designer fallback when Feature is off.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Areas",
                BodyMarkdown = """
                    Switch header / content / footer / pane. Page body lives in the **content** Area.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Properties",
                BodyMarkdown = """
                    Selected row, cell, or widget uses schema-driven fields in the side rail.
                    Relation / Related pickers reference catalog or pages (no model builder).
                    """
            }
        ]
    };
}
