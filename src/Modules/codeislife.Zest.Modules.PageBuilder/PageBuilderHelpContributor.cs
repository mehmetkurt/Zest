using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.PageBuilder;

/// <summary>
/// Legacy <c>page-builder</c> NavKey yardımı — birincil yüzey <c>Zest.Studio</c> (/admin/studio).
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
        Title = "Page builder → Studio",
        Summary = "Bu Feature legacy’dir. Sayfa tasarımı Zest.Studio hub’ında (/admin/studio). Save ≠ Publish.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Nereye gittim?",
                BodyMarkdown = """
                    `/admin/page-builder` kalıcı olarak **Studio**’ya yönlendirilir (`301` → `/admin/studio`).
                    Menü katkısı boştur; birincil hub `Zest.Studio` Feature’ındadır.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Ne yapmalıyım?",
                BodyMarkdown = """
                    - **Studio** menüsü veya `/admin/studio` — sayfa listesi / designer girişi
                    - **Sayfalar** → edit — `#zest-canvas` island (`data-studio` Studio açıkken)
                    - Pane atamaları — `/admin/panes` (header/footer/pane Area köprüsü)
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
        Title = "Page builder → Studio",
        Summary = "This Feature is legacy. Design lives in the Zest.Studio hub (/admin/studio). Save ≠ Publish.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Where did this go?",
                BodyMarkdown = """
                    `/admin/page-builder` permanently redirects to **Studio** (`301` → `/admin/studio`).
                    Admin menu is empty; the primary hub is the `Zest.Studio` Feature.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "What should I use?",
                BodyMarkdown = """
                    - **Studio** menu or `/admin/studio` — page list / designer entry
                    - **Pages** → edit — `#zest-canvas` island (`data-studio` when Studio is on)
                    - Pane assignments — `/admin/panes` (header/footer/pane Area bridge)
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
