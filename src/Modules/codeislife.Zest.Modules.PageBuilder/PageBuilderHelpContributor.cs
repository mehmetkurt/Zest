using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// PageBuilder studio hub bağlamsal yardım — <c>page-builder</c> NavKey.
/// </summary>
public sealed class PageBuilderHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        StudioTr(),
        StudioEn()
    ];

    private static ZestAdminHelpDocument StudioTr() => new()
    {
        PageId = "page-builder",
        Culture = "tr-TR",
        Title = "Page builder nasıl kullanılır?",
        Summary = "Opsiyonel Feature özeti. Asıl tasarım Contents canvas’ta (Save ≠ Publish).",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Burada Feature durumu ve landed yetenekler listelenir. Sayfa düzenlemek için **Sayfalar**’a gidin;
                    editör `#zest-canvas` island’ıdır.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Canvas’ta neler var?",
                BodyMarkdown = """
                    - **Area chrome** — satır / hücre / widget bar (hit-area, sticky seçim)
                    - **Yapı panosu** — kopyala / yapıştır / çoğalt + undo (Ctrl+C/V/D)
                    - **Sayfa geçişi** — aranabilir lookup; dirty ise «Geç (sil)»
                    - **Widget ayarları** — align / boolean / color / select / icon
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Save ≠ Publish",
                BodyMarkdown = """
                    Taslak kaydı (autosave / Save) canlıyı değiştirmez. Yayın için Contents Publish yetkisi gerekir.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument StudioEn() => new()
    {
        PageId = "page-builder",
        Culture = "en-US",
        Title = "How to use Page builder",
        Summary = "Optional Feature overview. Design happens in the Contents canvas (Save ≠ Publish).",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "What this screen does",
                BodyMarkdown = """
                    Shows Feature status and landed capabilities. To edit a page, open **Pages**;
                    the designer is the `#zest-canvas` island.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "What is in the canvas?",
                BodyMarkdown = """
                    - **Area chrome** — row / cell / widget bars (hit-area, sticky selection)
                    - **Structure clipboard** — copy / paste / duplicate + undo (Ctrl+C/V/D)
                    - **Page switcher** — searchable lookup; dirty confirm «Leave (discard)»
                    - **Widget settings** — align / boolean / color / select / icon
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Save ≠ Publish",
                BodyMarkdown = """
                    Saving a draft (autosave / Save) does not change the live page. Publishing needs Contents Publish permission.
                    """
            }
        ]
    };
}
