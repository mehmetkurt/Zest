using codeislife.Zest.Core.Admin.Help;

namespace codeislife.Zest.Web.Admin.Admin;

/// <summary>
/// Host shell yardım belgeleri — Dashboard / Ayarlar / Kurulum / Auth / Site / Siteler.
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
        InstallationEn(),
        AuthTr(),
        AuthEn(),
        SiteTr(),
        SiteEn(),
        SitesTr(),
        SitesEn()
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

    private static ZestAdminHelpDocument AuthTr() => new()
    {
        PageId = "settings-auth",
        Culture = "tr-TR",
        Title = "Auth / OIDC nasıl okunur?",
        Summary = "Giriş yöntemini, kimlik deposunu ve yetki eşlemelerini gösterir. Çoğu alan salt okunur teşhistir; yazma Kullanıcılar veya kurulum sihirbazındadır.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Ne zaman kullanırsınız?",
                BodyMarkdown = """
                    - Aktif giriş modunu (yerel hesap / OpenIdConnect) doğrularken.
                    - OIDC Authority, ClientId ve scope değerlerini kontrol ederken.
                    - Kimlik sağlayıcı rollerinin Zest yetkilerine nasıl eşlendiğini incelerken.
                    - Yerel kullanıcı yazmanın bu modda açık mı kapalı mı olduğunu görmek için.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Alanlar (günlük dil)",
                BodyMarkdown = """
                    - **Giriş modu** — ziyaretçinin Admin’e nasıl girdiği.
                    - **Kimlik deposu** — yerel hesapların nerede tutulduğu (ilişkisel DB veya belge deposu).
                    - **Kullanıcı yazma politikası** — bu ekrandan / Kullanıcılar’dan hesap eklenip eklenemeyeceği.
                    - **OpenIdConnect** — dış kimlik sağlayıcı adresi, istemci kimliği, geri dönüş yolu, claim türleri.
                    - **ClaimMappings** — dış rol/grup değerlerinin `zest.edit`, `zest.publish` vb. yetkilere dönüşümü.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Üstteki mod ve depo satırlarını okuyun.
                    2. OIDC kullanıyorsanız Authority / ClientId doluluğunu doğrulayın (sır gizli tutulur).
                    3. ClaimMappings tablosunda aktif eşlemeleri kontrol edin; örnekler `<details>` içindedir.
                    4. Yerel hesap yönetimi için **Kullanıcılar**a gidin (OIDC yazma kapalıysa ekleme yapılamaz).

                    Mod değiştirme kurulum / yapılandırma işidir; günlük içerik işi Sayfalar / Medya / Formlar’dadır.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Güvenlik notu",
                BodyMarkdown = """
                    Geliştirme seed parolaları yalnızca Development ortamında `<details>` altında görünür. Üretimde seed string paylaşmayın; canlı IdP CookieStub’ta zorunlu değildir. MFA / sosyal giriş bu fazda OUT’tur.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument AuthEn() => new()
    {
        PageId = "settings-auth",
        Culture = "en-US",
        Title = "How to read Auth / OIDC",
        Summary = "Shows sign-in mode, identity store, and permission mappings. Most fields are diagnostics; writing happens under Users or setup.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "When to use it",
                BodyMarkdown = """
                    - Confirming active sign-in mode (local accounts / OpenIdConnect).
                    - Checking OIDC Authority, ClientId, and scopes.
                    - Reviewing how IdP roles map to Zest permissions.
                    - Seeing whether local user write is allowed in this mode.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Fields in plain language",
                BodyMarkdown = """
                    - **Sign-in mode** — how operators enter Admin.
                    - **Identity store** — where local accounts live (relational DB or document store).
                    - **Users write policy** — whether accounts can be created from Users.
                    - **OpenIdConnect** — IdP URL, client id, callback, claim types.
                    - **ClaimMappings** — how external roles become `zest.edit`, `zest.publish`, etc.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Read mode and store at the top.
                    2. If using OIDC, confirm Authority / ClientId (secret stays hidden).
                    3. Check active ClaimMappings; samples sit in `<details>`.
                    4. Manage local accounts under **Users** (blocked when OIDC write is closed).

                    Changing mode is an install/config job; daily content work lives in Pages / Media / Forms.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Security note",
                BodyMarkdown = """
                    Dev seed passwords appear only under Development `<details>`. Do not share seed strings in production; a live IdP is not required for CookieStub. MFA / social sign-in are OUT for this phase.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SiteTr() => new()
    {
        PageId = "settings-site",
        Culture = "tr-TR",
        Title = "Site kimliği nasıl ayarlanır?",
        Summary = "Marka adı, header/footer menüleri, KVKK bandı, Organization bilgisi ve kayan iletişim şeridi buradan düzenlenir.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Bu ekranın işi",
                BodyMarkdown = """
                    Public sitede görünen kimlik ve chrome’u kaydedersiniz: marka metni, navigasyon linkleri, KVKK bandı, arama motoru Organization alanları ve isteğe bağlı kayan iletişim.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Bölümler",
                BodyMarkdown = """
                    - **Kimlik** — brand / site adı header’da görünür.
                    - **Organization** — arama sonuçları ve yapılandırılmış veri için resmi ad, URL, logo.
                    - **Header / Footer IA** — üst ve alt menü satırları (etiket + URL).
                    - **KVKK bandı** — alt bilgilendirme metni ve bağlantı.
                    - **Floating contact** — sabit iletişim şeridi (telefon / WhatsApp vb.).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Marka ve Organization alanlarını doldurun.
                    2. Header/Footer satırlarını ekleyin veya düzenleyin.
                    3. Kaydet’e basın — overlay kalıcıdır; varsayılanlar paket dosyasından gelir.
                    4. Public siteyi yenileyerek chrome’u doğrulayın.

                    Hostname → site eşlemesi için **Siteler** ekranına gidin.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SiteEn() => new()
    {
        PageId = "settings-site",
        Culture = "en-US",
        Title = "How to set Site identity",
        Summary = "Brand name, header/footer nav, disclosure band, Organization fields, and floating contact live here.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Purpose",
                BodyMarkdown = """
                    You save Public chrome and identity: brand text, nav links, disclosure band, Organization for search, and optional floating contact.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Sections",
                BodyMarkdown = """
                    - **Identity** — brand / site name in the header.
                    - **Organization** — legal name, URL, logo for structured data.
                    - **Header / Footer IA** — top and bottom nav rows (label + URL).
                    - **Disclosure band** — footer notice text and link.
                    - **Floating contact** — sticky contact strip (phone / WhatsApp, etc.).
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Fill brand and Organization.
                    2. Add or edit Header/Footer rows.
                    3. Save — overlay persists; package defaults remain the baseline.
                    4. Refresh Public to verify chrome.

                    For hostname → site mapping, open **Sites**.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SitesTr() => new()
    {
        PageId = "settings-sites",
        Culture = "tr-TR",
        Title = "Siteler kataloğu nasıl kullanılır?",
        Summary = "Hostname’leri site kimliklerine eşlersiniz. Bu basit bir katalogdır; tam çok kiracılı shell değildir.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "Ne zaman kullanırsınız?",
                BodyMarkdown = """
                    - Aynı kurulumda birden fazla hostname (ör. `www` ve `demo`) ayırırken.
                    - Hangi isteğin hangi site kimliğiyle çözüldüğünü kontrol ederken.
                    - Destek için ambient / teşhis değerlerini okurken.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Nasıl çözülür?",
                BodyMarkdown = """
                    Public taraf sırayla Host başlığını, isteğe bağlı `?site=` sorgu parametresini ve `X-Zest-Site` başlığını okur. Eşleşen kayıt yoksa varsayılan site kullanılır.

                    Admin’de ambient satırı o an çözülen site kimliğini gösterir.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "İş akışı",
                BodyMarkdown = """
                    1. Listeye site kimliği + hostname ekleyin.
                    2. Kaydedin; çakışan hostname’leri ayırın.
                    3. Public’te hostname veya teşhis uç noktalarıyla doğrulayın.

                    Tam tenant izolasyonu / marketplace shell bu fazda yoktur — yalnızca hostname kataloğu.
                    """
            }
        ]
    };

    private static ZestAdminHelpDocument SitesEn() => new()
    {
        PageId = "settings-sites",
        Culture = "en-US",
        Title = "How to use the Sites catalog",
        Summary = "Map hostnames to site ids. This is a simple catalog — not a full multi-tenant shell.",
        Sections =
        [
            new ZestAdminHelpSection
            {
                Title = "When to use it",
                BodyMarkdown = """
                    - Separating hostnames (e.g. `www` vs `demo`) in one install.
                    - Checking which site id a request resolves to.
                    - Reading ambient / diagnostic values for support.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "How resolution works",
                BodyMarkdown = """
                    Public reads Host, optional `?site=`, then `X-Zest-Site`. If nothing matches, the default site is used.

                    The ambient line in Admin shows the currently resolved site id.
                    """
            },
            new ZestAdminHelpSection
            {
                Title = "Workflow",
                BodyMarkdown = """
                    1. Add site id + hostname rows.
                    2. Save; keep hostnames unique.
                    3. Verify on Public via hostname or diagnostic endpoints.

                    Full tenant isolation / marketplace shell is OUT — hostname catalog only.
                    """
            }
        ]
    };
}
