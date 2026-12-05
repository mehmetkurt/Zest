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
        Summary = "Katalog ürünlerini şema yolunda oluşturur, düzenler ve yayınlarsınız. Sepet yoktur; teklif formu ayrıdır.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Birincil yüzey `/admin/catalog/product`. Liste + ayrı oluşturma + detay fieldset (fiyat, SEO, kapak, galeri, teknik özellik). Yayın checkbox’ı / yetkisi canlı görünürlüğü kontrol eder.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. **Yeni ürün** ile oluşturun veya listeden **Detay**.
                    2. Detayda kategori, fiyat, gövde ve medya alanlarını doldurun.
                    3. Kaydedin; yayın yetkiniz varsa canlıya alın.
                    4. Public keşif `/urunler` ve Content API canlı kayıtları okur.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İlgili yüzeyler",
                BodyMarkdown = """
                    - **Kategoriler / Projeler / Yazılar** — aynı `/admin/catalog/{alias}` kalıbı.
                    - **İçerik tipleri** — şema listesi; satırdaki **Katalog** birincil CRUD’a açılır.
                    - Eski `/admin/products` URL’leri şema yoluna yönlenir.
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
        Summary = "Create, edit, and publish catalog products on the schema path. No cart — quote form is separate.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Primary surface `/admin/catalog/product`. List + separate create + detail fieldsets (price, SEO, cover, gallery, specs). Publish controls live visibility.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Use **New product** or open **Detail**.
                    2. Fill category, price, body, and media on detail.
                    3. Save; publish when you have permission.
                    4. Public discovery `/urunler` and Content API read live entries.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Related surfaces",
                BodyMarkdown = """
                    - **Categories / Projects / Articles** — same `/admin/catalog/{alias}` pattern.
                    - **Content types** — schema list; row **Catalog** opens primary CRUD.
                    - Legacy `/admin/products` URLs redirect to the schema path.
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
        Summary = "Kayıtlı içerik tipi şemalarını görür ve birincil katalog düzenleyicisine geçersiniz. Tam CPT editörü yoktur.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Tip listesi + kayıt stub’u. Katalog CRUD birincil yolu satırdaki **Katalog** (`/admin/catalog/{alias}`); menüdeki Ürünler / Kategoriler / Projeler / Yazılar aynı yola gider.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Ne zaman buradan?",
                BodyMarkdown = """
                    - Yeni tip kaydetmek veya şema alan sayısını görmek için.
                    - Özel (sistem dışı) bir tipin katalog kaydına **Katalog** ile girmek için.
                    - Günlük ürün/proje CRUD menü satırlarından yapılır; iki ayrı form yüzeyi yoktur.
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
        Summary = "Browse registered schemas and open the primary catalog editor. Full CPT UI is out of scope.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Type list + register stub. Primary catalog CRUD is the row **Catalog** link (`/admin/catalog/{alias}`); sidebar Products / Categories / Projects / Articles point to the same path.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "When to use this page",
                BodyMarkdown = """
                    - To register a type or inspect field counts.
                    - To open catalog records for a custom (non-system) type via **Catalog**.
                    - Daily product/project CRUD is via menu rows; there is no second form surface.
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
