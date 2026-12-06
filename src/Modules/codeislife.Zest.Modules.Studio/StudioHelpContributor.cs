using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.Studio;

/// <summary>Page Studio bağlamsal yardım — <c>studio</c> PageId/NavKey. Feature id <c>Zest.Studio</c>.</summary>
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
        Title = "Page Studio (Sayfa stüdyosu) nasıl kullanılır?",
        Summary = "CMS sayfa / layout stüdyosu. Üç panel · DnD · şema properties. Save ≠ Publish. Odoo yalnız UX ilhamı (parity yok).",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Ürün cümlesi",
                BodyMarkdown = """
                    **Page Studio** = CMS sayfa / layout stüdyosu (`Zest.Studio`).
                    Odoo referansı yalnız: element tanınır, şema-driven properties, DnD, üç panel —
                    **model / view / automation parity yoktur**.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "In-context (Toggle Studio)",
                BodyMarkdown = """
                    `/admin/pages` satırından **Studio’yu aç** veya draft önizlemeden aynı CTA —
                    immersive fullscreen shell (`/admin/pages/{id}/edit`). Hub yalnız durum sayfasıdır.
                    Topbar **Close** → sayfa listesi veya `returnUrl`. Admin üst barda sticky **Page Studio**.
                    Feature kapalıysa CTA «Düzenle» kalır; edit fallback island ile çalışır.
                    """
            },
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
                    Satır: arka plan / padding / hizalama (canvas’ta görünür). Görsel: URL + alt + Medyadan seç.
                    Klavye: Delete sil · Esc seçimi temizle · Ctrl/Cmd+Z geri · Shift+Z ileri.
                    Relation / Related alanlar katalog veya sayfa referansı seçer (model builder / kolon üretimi yok).
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument StudioEn() => new()
    {
        PageId = "studio",
        Culture = "en-US",
        Title = "How to use Page Studio?",
        Summary = "CMS page / layout studio. Three panels · DnD · schema properties. Save ≠ Publish. Odoo is UX inspiration only (no parity).",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Product sentence",
                BodyMarkdown = """
                    **Page Studio** is the CMS page / layout studio (`Zest.Studio`).
                    Odoo inspires only recognizable elements, schema-driven properties, DnD, and three panels —
                    **no model / view / automation parity**.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "In-context (Toggle Studio)",
                BodyMarkdown = """
                    From `/admin/pages` use **Open Studio**, or the same CTA on draft preview —
                    immersive fullscreen shell at `/admin/pages/{id}/edit`. The hub is status-only.
                    Topbar **Close** returns to the page list or `returnUrl`. Sticky **Page Studio** in Admin header.
                    Without the Feature, the list keeps **Edit** and the fallback island still works.
                    """
            },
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
                    Row: background / padding / align (visible on canvas). Image: URL + alt + media picker.
                    Keyboard: Delete removes · Esc clears · Ctrl/Cmd+Z undo · Shift+Z redo.
                    Relation / Related pickers reference catalog or pages (no model builder / schema columns).
                    """
            }
        ]
    };
}
