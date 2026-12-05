using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.Contents;

/// <summary>
/// Contents Feature bağlamsal yardım — pages / products / content-types NavKey.
/// Core layout’a CT yardımı gömülmez; katkı Feature DI ile gelir.
/// </summary>
public sealed class ContentsHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        PagesTr(),
        PagesEn(),
        ProductsTr(),
        ProductsEn(),
        ContentTypesTr(),
        ContentTypesEn()
    ];

    private static ZestAdminHelpDocument PagesTr() => new()
    {
        PageId = "pages",
        Culture = "tr-TR",
        Title = "Sayfalar nasıl kullanılır?",
        Summary = "Site sayfalarını oluşturur, taslak kaydeder ve yayınlarsınız. Kaydetmek yayınlamak değildir.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Liste ve oluşturma burada; düzenleme ekranında canvas açılır. Taslak kaydı canlı siteyi değiştirmez — **Yayınla** ayrı yetki ve adımdır.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. **Yeni sayfa** ile başlık / slug verin (veya listeden mevcut satırı açın).
                    2. Editörde satır / hücre / widget yerleştirin; **Kaydet** taslağı yazar.
                    3. Canlıya almak için **Yayınla**; geri almak için **Yayından kaldır**.
                    4. Gerekirse sürüm listesinden eski taslağa dönün (geri yükleme ≠ yayın).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İpuçları",
                BodyMarkdown = """
                    - Slug Public URL’dir; değiştirirken kırık linklere dikkat edin.
                    - Önizleme token’lı ayrı pencerede açılır; draft ≠ live.
                    - Sayfa tasarımcısı hub’ı opsiyoneldir — asıl iş bu listedeki **Düzenle** ile yapılır.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument PagesEn() => new()
    {
        PageId = "pages",
        Culture = "en-US",
        Title = "How to use Pages",
        Summary = "Create pages, save drafts, and publish. Saving is not publishing.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    List and create here; the edit screen mounts the canvas. Saving a draft does not change the live site — **Publish** is a separate step and permission.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Use **New page** with title / slug (or open a row).
                    2. Place rows / cells / widgets; **Save** writes the draft.
                    3. **Publish** to go live; **Unpublish** to take it down.
                    4. Optionally restore an older draft from revisions (restore ≠ publish).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Tips",
                BodyMarkdown = """
                    - Slug is the Public URL — watch for broken links when renaming.
                    - Preview opens with a token; draft ≠ live.
                    - The Page builder hub is optional — day-to-day work starts from **Edit** on this list.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument ProductsTr() => new()
    {
        PageId = "products",
        Culture = "tr-TR",
        Title = "Ürünler nasıl kullanılır?",
        Summary = "Katalog ürünlerini oluşturur, düzenler ve yayınlarsınız. Sepet yoktur; teklif formu ayrıdır.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Tip-özel ürün listesi ve oluşturma formu. Detayda fiyat, SEO, kapak, galeri ve teknik özellik alanlarını doldurursunuz. Yayın checkbox’ı / yetkisi canlı görünürlüğü kontrol eder.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Üst formdan ad / slug ile oluşturun veya listeden **Düzenle**.
                    2. Detayda kategori slug, fiyat, gövde ve medya alanlarını doldurun.
                    3. Kaydedin; yayın yetkiniz varsa canlıya alın.
                    4. Public keşif `/urunler` ve Content API canlı kayıtları okur.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İlgili yüzeyler",
                BodyMarkdown = """
                    - **Kategoriler** — ürün grupları.
                    - **İçerik tipleri / Katalog** — şema tabanlı aynı kayıtlar (`/admin/catalog/…`); tip-özel ekran günlük yol.
                    - **Projeler / Yazılar** — aynı katalog kalıbının diğer tipleri.
                    - Sepet / ödeme gateway bu fazda yoktur; CTA genelde teklif formuna gider.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument ProductsEn() => new()
    {
        PageId = "products",
        Culture = "en-US",
        Title = "How to use Products",
        Summary = "Create, edit, and publish catalog products. No cart — quote form is separate.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Type-specific product list and create form. Detail holds price, SEO, cover, gallery, and specs. Publish controls live visibility.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Create with name / slug or open **Edit**.
                    2. Fill category slug, price, body, and media on detail.
                    3. Save; publish when you have permission.
                    4. Public discovery `/urunler` and Content API read live entries.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Related surfaces",
                BodyMarkdown = """
                    - **Categories** — product groups.
                    - **Content types / Catalog** — schema-driven same records (`/admin/catalog/…`); type-specific UI is the daily path.
                    - **Projects / Articles** — the same catalog pattern for other types.
                    - Cart / payment gateway are OUT; CTAs usually go to the quote form.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument ContentTypesTr() => new()
    {
        PageId = "content-types",
        Culture = "tr-TR",
        Title = "İçerik tipleri ve katalog",
        Summary = "Kayıtlı içerik tipi şemalarını görür ve şema tabanlı katalog düzenleyicisine geçersiniz. Tam CPT editörü yoktur.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Tip listesi + kayıt stub’u. Ürün / kategori / proje / yazı için günlük CRUD tip-özel menüdedir; buradaki **Katalog** linki şema alanlarıyla aynı kayıtlara gider.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Ne zaman şema yolu?",
                BodyMarkdown = """
                    - Tip-özel formda olmayan bir alanı doldurmanız gerektiğinde.
                    - Yeni kayıtlı tipi denemek veya şema alanlarını doğrulamak için.
                    - Operatör bilinci: iki yüzey aynı veriyi paylaşır; hangisini birincil sayacağınız ekip kararıdır (ileride birleştirme).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Sınırlar",
                BodyMarkdown = """
                    Full document-type builder / marketplace CPT yok. Sistem tipleri seed ile gelir; yeni tip kaydı yetki ister.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument ContentTypesEn() => new()
    {
        PageId = "content-types",
        Culture = "en-US",
        Title = "Content types and catalog",
        Summary = "Browse registered schemas and open the schema-driven catalog editor. Full CPT UI is out of scope.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Type list + register stub. Daily CRUD for products / categories / projects / articles lives on type-specific menus; **Catalog** links open the same records with schema fields.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "When to use the schema path",
                BodyMarkdown = """
                    - When you need a field missing from the type-specific form.
                    - To try a registered type or verify schema fields.
                    - Note: both surfaces share data; which is primary is a team decision (merge planned later).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Limits",
                BodyMarkdown = """
                    No full document-type builder / CPT marketplace. System types come from seed; registering types needs permission.
                    """
            }
        ]
    };
}
