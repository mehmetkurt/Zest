using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.Media;

/// <summary>
/// Media Feature bağlamsal yardım — <c>media</c> NavKey.
/// </summary>
public sealed class MediaHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        LibraryTr(),
        LibraryEn()
    ];

    private static ZestAdminHelpDocument LibraryTr() => new()
    {
        PageId = "media",
        Culture = "tr-TR",
        Title = "Medya kütüphanesi nasıl kullanılır?",
        Summary = "Görselleri ve dosyaları yükler, alt metin ekler ve başka ekranlardaki picker’dan seçersiniz.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Kütüphane listesi, yükleme ve alt metin envanteri. Ürün / sayfa formlarındaki medya alanları aynı kütüphaneyi **picker** ile açar.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Dosya seçip yükleyin (çoklu seçim desteklenir).
                    2. Her görsele anlamlı **alt metin** yazın — erişilebilirlik ve SEO için.
                    3. Eksik alt’ları `?altMissing=1` filtresiyle listeleyin.
                    4. Başka bir formda picker açıldığında buradaki varlıkları seçin.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İpuçları ve sınırlar",
                BodyMarkdown = """
                    - Küçük önizlemeler otomatik üretilir (WebP varyant); gerekirse yeniden üretilebilir.
                    - Yayın politikası eksik alt metni yumuşak uyarı veya sert blok olarak ayarlanabilir.
                    - Bulut blob (S3) bu fazda yoktur — disk depolama.
                    - Picker demosu yalnızca Development ortamında görünür.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument LibraryEn() => new()
    {
        PageId = "media",
        Culture = "en-US",
        Title = "How to use the Media library",
        Summary = "Upload images and files, add alt text, and pick assets from other screens.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Library list, upload, and alt inventory. Product / page media fields open the same library via the **picker**.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Choose files and upload (multi-select supported).
                    2. Write meaningful **alt text** on each image — accessibility and SEO.
                    3. Filter missing alts with `?altMissing=1`.
                    4. From other forms, open the picker and select library assets.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Tips and limits",
                BodyMarkdown = """
                    - Thumbnails are generated automatically (WebP variants); regenerate when needed.
                    - Publish policy may soft-warn or hard-block missing alt.
                    - Cloud blob (S3) is OUT — disk storage.
                    - Picker demo UI appears only in Development.
                    """
            }
        ]
    };
}
