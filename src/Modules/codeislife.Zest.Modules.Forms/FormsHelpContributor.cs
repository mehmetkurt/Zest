using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Modules.Forms;

/// <summary>
/// Forms Feature bağlamsal yardım — <c>forms</c> / <c>forms-inbox</c> NavKey.
/// </summary>
public sealed class FormsHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        DefinitionsTr(),
        DefinitionsEn(),
        InboxTr(),
        InboxEn()
    ];

    private static ZestAdminHelpDocument DefinitionsTr() => new()
    {
        PageId = "forms",
        Culture = "tr-TR",
        Title = "Formlar nasıl kullanılır?",
        Summary = "Form tanımlarını oluşturur, alan/adım/koşul düzenler ve yayınlarsınız. Gelen yanıtlar Gönderim kutusundadır.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Tanım listesi ve hızlı oluşturma. Detay ekranında alanlar, adımlar ve görünürlük koşulları builder ile kaydedilir. Public HTML / Content API canlı tanımı okur.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Ad / slug ile yeni form oluşturun (veya seed `iletisim` / `teklif` / `partner` kullanın).
                    2. **Detay**da alan ekleyin; çok adımlı formlarda adım ve koşulları ayarlayın.
                    3. Kaydedin; yayın yetkisiyle canlıya alın.
                    4. Yanıtları **Gönderim kutusu**ndan filtreleyip inceleyin.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İpuçları",
                BodyMarkdown = """
                    - Zorunlu onay kutuları (KVKK) Public submit’te görünür alanlarla doğrulanır.
                    - Webhook / e-posta bildirimi **Ayarlar → Form bildirimleri** overlay’indedir.
                    - Gelişmiş alan DSL’si builder’ın altındadır; günlük kullanımda builder yeterlidir.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument DefinitionsEn() => new()
    {
        PageId = "forms",
        Culture = "en-US",
        Title = "How to use Forms",
        Summary = "Create definitions, edit fields/steps/conditions, and publish. Submissions land in the inbox.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Definition list and quick create. Detail saves fields, steps, and visibility via the builder. Public HTML / Content API read the live definition.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Create with name / slug (or use seed `iletisim` / `teklif` / `partner`).
                    2. On **Detail**, add fields; set steps and conditions for multi-step forms.
                    3. Save; publish when allowed.
                    4. Review replies in the **Inbox**.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Tips",
                BodyMarkdown = """
                    - Required consent checkboxes are validated on Public submit for visible fields.
                    - Webhook / email notify lives under **Settings → Form notifications**.
                    - Advanced field DSL sits under the builder; day-to-day work uses the builder UI.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument InboxTr() => new()
    {
        PageId = "forms-inbox",
        Culture = "tr-TR",
        Title = "Gönderim kutusu nasıl kullanılır?",
        Summary = "Formlardan gelen yanıtları filtreleyip satır detayında incelersiniz.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Tüm (veya seçili formun) gönderimlerini listeler. Üstteki filtre çipleri teklif / partner / iletişim gibi bilinen slug’lara kısayoldur.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Form filtresini seçin (veya tümü).
                    2. Tabloda arama / sıralama kullanın.
                    3. Satırı açarak alan değerlerini okuyun.
                    4. Tanım düzenlemek için Formlar listesine veya detaya dönün.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İpuçları",
                BodyMarkdown = """
                    Bildirimler (webhook/SMTP) gönderim anında best-effort çalışır; kutu her zaman kalıcı kaydı gösterir. API path’leri operatör runbook’undadır — bu panel günlük okuma içindir.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument InboxEn() => new()
    {
        PageId = "forms-inbox",
        Culture = "en-US",
        Title = "How to use the Forms inbox",
        Summary = "Filter and inspect submissions from your forms.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    Lists submissions for all forms or one selected definition. Filter chips shortcut known slugs such as quote / partner / contact.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Pick a form filter (or all).
                    2. Search / sort the table.
                    3. Open a row to read field values.
                    4. Return to Forms list/detail to edit the definition.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Tips",
                BodyMarkdown = """
                    Notify (webhook/SMTP) is best-effort at submit time; the inbox always shows the persisted record. API paths belong in the operator runbook — this panel is for daily reading.
                    """
            }
        ]
    };
}
