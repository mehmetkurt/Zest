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
        Title = "Page builder → Page Studio",
        Summary = "Bu Feature legacy’dir. Sayfa tasarımı Page Studio hub’ında (`Zest.Studio`, /admin/studio). Save ≠ Publish.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Nereye gittim?",
                BodyMarkdown = """
                    `/admin/page-builder` kalıcı olarak **Page Studio**’ya yönlendirilir (`301` → `/admin/studio`).
                    Menü katkısı boştur; birincil hub `Zest.Studio` (display: Page Studio / Sayfa stüdyosu).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Ne yapmalıyım?",
                BodyMarkdown = """
                    - **Sayfa stüdyosu** menüsü veya `/admin/studio` — durum + Sayfalar deep-link
                    - **Sayfalar** → edit — `#zest-canvas` island (`data-studio` Page Studio açıkken)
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
        Title = "Page builder → Page Studio",
        Summary = "This Feature is legacy. Design lives in the Page Studio hub (`Zest.Studio`, /admin/studio). Save ≠ Publish.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Where did this go?",
                BodyMarkdown = """
                    `/admin/page-builder` permanently redirects to **Page Studio** (`301` → `/admin/studio`).
                    Admin menu is empty; the primary hub is the `Zest.Studio` Feature (display: Page Studio).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "What should I use?",
                BodyMarkdown = """
                    - **Page Studio** menu or `/admin/studio` — status + Pages deep-link
                    - **Pages** → edit — `#zest-canvas` island (`data-studio` when Page Studio is on)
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
