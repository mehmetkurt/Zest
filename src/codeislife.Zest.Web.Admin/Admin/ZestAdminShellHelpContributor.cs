using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Web.Admin.Admin;

/// <summary>
/// Host shell yardım belgeleri — Dashboard / Ayarlar / Kurulum.
/// Feature sayfaları kendi <see cref="IZestAdminHelpContributor"/> ile ekler (Core’a CT gömme yok).
/// </summary>
public sealed class ZestAdminShellHelpContributor : IZestAdminHelpContributor
{
    public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
    [
        DashboardTr(),
        DashboardEn(),
        SettingsTr(),
        SettingsEn(),
        InstallationTr(),
        InstallationEn()
    ];

    private static ZestAdminHelpDocument DashboardTr() => new()
    {
        PageId = "dashboard",
        Culture = "tr-TR",
        Title = "Dashboard nasıl kullanılır?",
        Summary = "Yönetim paneline ilk giriş noktanız. Yetkinize açık kısayollar buradan listelenir.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Ne görürsünüz?",
                BodyMarkdown = """
                    Ortadaki kutular, sol menüdeki sayfalara giden kısayollardır. Yalnızca hesabınızın yetkisi olanlar görünür.

                    Üst başlık her zaman bulunduğunuz ekranın adını gösterir.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Nasıl gezinirsiniz?",
                BodyMarkdown = """
                    - Sol menüden bölüme gidin (Sayfalar, Medya, Formlar, Ayarlar…).
                    - Dashboard’daki bir kutuya tıklayarak aynı sayfaya gidebilirsiniz.
                    - Sol altta adınız ve yetki özeti vardır; **Çıkış** ile oturumu kapatırsınız.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İpuçları",
                BodyMarkdown = """
                    Liste ekranlarında arama, filtre ve sıralama satırın üstündedir. Bir kaydı düzenlemek için satırdaki bağlantıyı kullanın.

                    Bu yardım panelini **Sabitle** ile açık bırakıp sayfayı kullanmaya devam edebilirsiniz.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument DashboardEn() => new()
    {
        PageId = "dashboard",
        Culture = "en-US",
        Title = "How to use the Dashboard",
        Summary = "Your Admin home. Shortcuts match the items you are allowed to open.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "What you see",
                BodyMarkdown = """
                    The tiles link to the same destinations as the left menu. Only items your account can open are listed.

                    The header always shows the name of the current screen.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "How to navigate",
                BodyMarkdown = """
                    - Use the left menu (Pages, Media, Forms, Settings…).
                    - Or click a dashboard tile to open the same page.
                    - Your name and capabilities are at the bottom left; use **Sign out** to leave.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Tips",
                BodyMarkdown = """
                    On list screens, search, filters and sorting sit above the table. Open a row link to edit.

                    **Pin** this help panel to keep reading while you work.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SettingsTr() => new()
    {
        PageId = "settings",
        Culture = "tr-TR",
        Title = "Ayarlar özeti",
        Summary = "Platform ayarlarına açılan hub. Her satır ayrı bir ayar ekranına gider.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Burada ayar **yapmazsınız**; hangi ayar grubuna gideceğinizi seçersiniz. Değişiklikler alt sayfalarda kaydedilir.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Gruplar (kısaca)",
                BodyMarkdown = """
                    - **Site kimliği** — site adı, marka, iletişim şeridi ve arama motoru kimlik bilgileri.
                    - **Siteler** — birden fazla site adı / hostname eşlemesi (basit katalog).
                    - **Form bildirimleri** — form gönderilince webhook veya e-posta bildirimi.
                    - **Temalar / Widget’lar** — yüklü temaları ve bileşen paketlerini görüntüleme (mağaza yok).
                    - **Kurulum** — ilk kurulum durumu ve seçili depolama / kimlik modu (teşhis).
                    - **Auth / OIDC** — giriş yöntemi ve kimlik eşlemeleri.
                    - **Kullanıcılar** — yerel hesapları yönetme (OIDC yazma kapalı olabilir).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. İlgili satıra tıklayın.
                    2. Alt sayfada alanları düzenleyin ve kaydedin.
                    3. Gerekirse **← Ayarlar** ile bu özet ekranına dönün.

                    Teknik alan adları teşhis için alt sayfalarda kalır; günlük kullanım için bu yardım yeterli olmalıdır.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SettingsEn() => new()
    {
        PageId = "settings",
        Culture = "en-US",
        Title = "Settings overview",
        Summary = "Hub for platform settings. Each row opens a dedicated screen.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    You do not edit values here — you choose which settings group to open. Changes are saved on the child pages.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Groups at a glance",
                BodyMarkdown = """
                    - **Site identity** — site name, brand, contact strip, search identity.
                    - **Sites** — hostname → site catalog (simple, not multi-tenant shell).
                    - **Form notifications** — webhook or email when a form is submitted.
                    - **Themes / Widgets** — installed themes and packages (no marketplace).
                    - **Installation** — first-run status and storage / identity mode (diagnostics).
                    - **Auth / OIDC** — sign-in mode and claim mapping.
                    - **Users** — local accounts (OIDC write may be closed).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Open a row.
                    2. Edit and save on the child page.
                    3. Return here with **← Settings** when needed.

                    Diagnostic field names stay on child pages; day-to-day use should live in this help.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument InstallationTr() => new()
    {
        PageId = "settings-installation",
        Culture = "tr-TR",
        Title = "Kurulum ekranı nasıl okunur?",
        Summary = "İlk kurulumun tamamlanıp tamamlanmadığını ve seçili depolama / giriş seçeneklerini gösterir. Çoğu alan salt okunur teşhistir.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Ne zaman kullanırsınız?",
                BodyMarkdown = """
                    - Kurulumun bitip bitmediğini kontrol ederken.
                    - Verinin nerede tutulduğunu (Sqlite / Postgres / Mongo) görmek istediğinizde.
                    - Giriş modunun (yerel hesap / OIDC) ne olduğunu doğrularken.
                    - Destek için kurulum özetini **Export JSON** ile indirirken.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Alanlar (günlük dil)",
                BodyMarkdown = """
                    - **Installed / Mode** — kurulum tamamlandı mı, nasıl kuruldu.
                    - **AllowReconfigure** — açıkken sihirbazı yeniden çalıştırabilirsiniz; kapalıysa salt okuma.
                    - **Persistence Provider** — içerik verisinin tutulduğu yer.
                    - **Auth Mode / IdentityStore** — kullanıcıların nasıl doğrulandığı ve nerede saklandığı.
                    - **Recipe** — ilk içerik şablonunun uygulanıp uygulanmadığı.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Dikkat",
                BodyMarkdown = """
                    Provider değiştirmek yeni kurulum varsayar; otomatik veri taşıma **yoktur**.

                    Yeniden yapılandırma açıksa `/admin/setup` sihirbazına gidin. Günlük içerik işleri için Sayfalar / Medya / Formlar ekranlarını kullanın — bu sayfa teşhis içindir.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Üstteki durum satırını okuyun (kurulu / bekleyen yeniden başlatma).
                    2. Seçiciler bölümünde aktif depolama ve auth değerlerini doğrulayın.
                    3. Gerekirse **Export JSON indir** ile özet alın.
                    4. Yalnızca bilinçli yeniden kurulumda setup sihirbazına dönün.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument InstallationEn() => new()
    {
        PageId = "settings-installation",
        Culture = "en-US",
        Title = "How to read Installation",
        Summary = "Shows whether first-run finished and which storage / sign-in options are active. Most fields are read-only diagnostics.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "When to use it",
                BodyMarkdown = """
                    - Checking whether installation completed.
                    - Seeing where data lives (Sqlite / Postgres / Mongo).
                    - Confirming sign-in mode (local accounts / OIDC).
                    - Downloading an **Export JSON** summary for support.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Fields in plain language",
                BodyMarkdown = """
                    - **Installed / Mode** — finished or not, and how it was installed.
                    - **AllowReconfigure** — when on, you may re-run the wizard; when off, read-only.
                    - **Persistence Provider** — where content data is stored.
                    - **Auth Mode / IdentityStore** — how users sign in and where accounts live.
                    - **Recipe** — whether the starter content template was applied.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Caution",
                BodyMarkdown = """
                    Changing the provider assumes a new install; there is **no** automatic data migration.

                    If reconfigure is allowed, use `/admin/setup`. For daily content work use Pages / Media / Forms — this screen is diagnostics.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Read the status line (installed / pending restart).
                    2. Confirm storage and auth selectors.
                    3. Download **Export JSON** if needed.
                    4. Return to the setup wizard only for intentional reconfiguration.
                    """
            }
        ]
    };
}
