# Zest

**Zest**, **code is life** tarafından geliştirilen modüler CMS iskeletidir.

| Kavram | Değer |
|--------|-------|
| Şirket | `code is life` |
| Ürün / CMS | `Zest` |
| Root namespace / solution | `codeislife.Zest` |
| Solution dosyası | `codeislife.Zest.slnx` |
| Hedef framework | `net11.0` (`Directory.Build.props`) |

Bağımsız solution kökü: Feature/Theme host sözleşmeleri, Admin/Public stub host’lar ve canvas mount noktası. Tam ürün davranışı sonraki fazlarda.

## Mimari özet

İki yüzey ayrı tutulur:

| Yüzey | Stack | Rol |
|-------|--------|-----|
| **Admin shell** | Razor Area `/admin` + Tailwind v4 + TypeScript ES modules (Vite) | CRUD, settings, listeler, medya picker kabuğu |
| **Canvas** | React 19 + TS + Vite **island** + SignalR `PreviewHub` | Page designer (`#zest-canvas`) |

- Full React Admin SPA yok · Blazor / Angular / Vue shell yok · Canvas birincil Blazor değil.
- Canvas-first: Row/Cell/Widget gövde; pane/region yan ürün (sözleşme).
- Content API ≠ Admin API · Draft ≠ live (Save ≠ Publish).

### Katmanlar

| Proje | Rol |
|-------|-----|
| `codeislife.Zest.Core` | Feature / Theme / Widget / Canvas / Contents / ContentTypes / Seo / Update / Media / Forms / Auth / Localization / Sites sözleşmeleri |
| `codeislife.Zest.Domain` | Domain varlıkları (`DynamicPage`, `ContentTypeDefinition`, `MediaAsset`, `FormDefinition`/`FormSubmission`, Row/Cell/Widget, `PageRevision`) |
| `codeislife.Zest.Infrastructure` | EF Core SQLite kalıcılık, ContentType registry, pane assignment, update pipeline, ledger, **disk blob** (`DiskBlobStorage`), theme registry, recipe executor, widget strategies, **Public SEO** (OG/Twitter/canonical + sitemap/robots + **JSON-LD** Organization/Product/BreadcrumbList + breadcrumb chrome), site/culture context |
| `codeislife.Zest.Web.Admin` | Yönetim host (shell + canvas mount + hubs + medya picker + update tetik) |
| `codeislife.Zest.Web.Public` | Genel site host (tema + widget render + recipe teşhis) |
| `Modules.Contents` / `Media` / `Forms` | Feature paketleri + `zest.module.json` |
| `Theme.Default` / `Theme.Harbor` / `Theme.UstaYapi` | Tema paketleri + `zest.theme.json` (Default + Harbor örnek + müşteri UstaYapi) |
| `Widget.Callout` (örnek) / `Hero` / `CategoryTiles` / `QuoteForm` / `TrustCounters` / `ProjectGallery` / `ProductGrid` / `SpecList` / `Faq` / `Testimonial` | Widget paketleri + `zest.widget.json` + `IWidgetRenderingStrategy` |
| `codeislife.Zest.Core.Tests` | Manifest / lifecycle / Contents / ContentTypes / Media / Forms / Themes / Recipes / Widgets / Update / Persistence / Site+Culture birim testleri |

### Modules / Theme / Widget sözleşmeleri

- Feature: `IZestFeature` + gömülü `zest.module.json` (EmbeddedResource)
- Theme: `IZestTheme` + gömülü `zest.theme.json` (zones/assets); paketler `Themes/`
- Recipe: `IZestRecipe` / `IZestRecipeExecutor` + `*.zest.json` (baseline içerik/tema; marketplace yok)
- Widget: `IWidgetRenderingStrategy` + gömülü `zest.widget.json`; keşif `AddZestWidgetStrategiesFromAssemblies` / `AddZestWidgetStrategy<T>` / `AddZestWidgets` / `UseZestWidgets`; **markup şablon** `templates/widgets/{id}.html` (+ `.item` / partial) + tema override; **global** `zest.settings.json` (`IZestSettings` + EF overlay) widget defaults + **`chrome.brand` / `headerNav` / `disclosureBand` / `organization` / `floatingContact`**
- Feature keşif: `AddZestFeaturesFromAssemblies` / `AddZestFeature<T>` / `AddZestFeatures`
- Tema keşif: `AddZestThemes` / `AddZestTheme<T>` / `AddZestThemesFromAssemblies` / `UseZestThemes` + `IZestThemeRegistry.SetActive` (aktif Default; Harbor örnek; `Theme.UstaYapi` müşteri; marketplace yok)
- Recipe: `AddZestRecipes` + `Zest:Recipes:RootPath` / `ApplyOnStartup` (boş = kör auto-apply yok)
- Yaşam döngüsü: Install → Activate → Deactivate (host `IHostedService` + `UseZestFeatures`)
- Public canvas: strategy registry → HTML; canvas FE registry ayrı kalır (tip id coexist); **widget marketplace yok**

### Durum (MVP iskelet)

| Parça | Durum |
|-------|--------|
| Feature host (`IZestFeature`, discovery/DI, lifecycle) | Gerçek wiring — Contents/Media/Forms Activate |
| Contents çekirdeği (`DynamicPage` Row/Cell/Widget) | Domain + `IPageDraftEditor` / `IPagePublisher` (Save ≠ Publish; **revision list/restore**); Admin shell `/admin/pages` liste+oluştur+edit (canvas) + `/admin/api/pages` (+ `/revisions`); Content `/api/pages/{slug}`; **EF SQLite kalıcı** |
| **ContentType registry + katalog** | `IContentTypeRegistry` + EF `ContentTypes` + JSON katalog; seed `page` + **`article` / `product` / `product-category` / `project`**; `ICatalogStore` + EF `CatalogEntries`; Admin `/admin/products` + `/admin/productcategories` + **`/admin/projects`** + **`/admin/articles`** (DataTable) + `/admin/api/catalog`; Public `/urunler` SSR discovery + **`/projeler`** + **`/yazi` liste/detay**; Content `/api/products*` + **`/api/projects*`** + **`/api/articles*`**; `product-grid` / `project-gallery` **queryMode**; fiyat gizlenebilir; CTA → `/teklif?urun=`; full CPT / cart yok |
| Media kütüphanesi | **Disk** `IBlobStorage` (`Zest:BlobStorage:RootPath`) + `IMediaLibrary` + **ImageSharp WebP** thumb/medium + on-demand regenerate + Admin `/admin/media` picker; **alt soft uyarı** + opsiyonel **`Zest:Media:RequireAlt`** hard gate; `thumbUrl`/`mediumUrl`; metadata **EF SQLite**; S3 yok |
| Forms runtime | `IFormRuntime` + `FormDefinition`/`FormSubmission`; Admin `/admin/forms` + builder UI (alan/adım/koşul) + **Gönderim kutusu** `/admin/forms/inbox?form=` (teklif/partner/iletisim filtre, DataTable) + `/admin/api/forms`; seed `iletisim` + **`teklif`** (telefon + KVKK) + **`partner`** (işbirliği şablonu, markasız); Public Content `GET/POST /api/forms/{slug}` + HTML `POST /teklif` + **`POST /partner`**; quote-form widget coexist; submit yalnızca görünür alanları doğrular; **outbound notify** `Zest:Forms:Notify` (webhook/SMTP, best-effort); **EF SQLite kalıcı** |
| Theme (`IZestTheme`, Themes/ paketleri) | `Theme.Default` **0.2.0** (Header/Content/Footer/**Sidebar**) + örnek `Theme.Harbor` **0.1.0** (Header/Content/**Aside**/Footer) + müşteri `Theme.UstaYapi` **0.2.4** (Galvaniz atölye Public skin — charcoal/steel + accent `#C8102E`; Header/Content/Footer/**FloatingContact**; skip-link/a11y + font `display=swap`; **callout + hero-slideshow markup override** + trust/project/faq/**testimonial** skin; SCSS tokens → `/themes/ustayapi/theme.css`); keşif/aktivasyon; **`IActiveThemeStore`** (EF `ActiveThemes` — Admin SetActive → Public restart-free; cookie değil); Public live HTML; marketplace yok; Theme.Forge/base değil |
| **Recipe / seed iskeleti** | `IZestRecipeCatalog` / `IZestRecipeExecutor` + **`recipes/baseline.zest.json` 0.3.0** (Harbor + home/katalog/urun-ornek/**referanslar**/**icerik**/iletisim/kvkk; **product-grid queryMode** / **project-gallery** / **testimonial** / **spec-list**) + opsiyonel `usta-baseline` müşteri örneği; `theme`/`panes`/`content` adımları; Public `GET/POST /_zest/recipes`; kör auto-apply yok |
| **Global pane/region assignment** | `IPaneRegionAssignmentStore` + EF `PaneAssignments`; Admin `/admin/panes` + `/admin/api/panes`; Public render atanmış zone HTML (Content canvas birincil kalır); marketplace yok |
| Update/Backup pipeline | `IUpdatePipeline`: Preflight → **Disk** Backup (`DiskBackupService` / `Zest:Backup:RootPath` — DB+blob+content dosya) → Lock → Migrate(**EF ledger**) → Verify; Restore gerçek dosya; failure: Down/restore + quarantine; Admin `/admin/updates` + `/admin/api/updates/*` **manuel tetik**; kör auto-update yok |
| **Persistans DB** | EF Core + SQLite (`AddZestPersistence` / `AddZestInfrastructure`); `Migrate` + seed; Pages/Media/Forms/ContentTypes/CatalogEntries/PaneAssignments/**ActiveThemes**/MigrationLedger; EnsureCreated yok |
| **Content API ≠ Admin API** | Admin `MapZestAdminApi` → `/admin/api/*` (draft/publish/yönetim + catalog); Content `MapZestContentApi` → `/api/*` (live + products + **projects** + **articles**); marketplace yok |
| **Admin auth / IdP iskeleti** | Varsayılan CookieStub (`AddZestAdminAuth` / `Zest:Auth`); capability’ler (`zest.edit` ≠ `zest.publish` + media/forms/ct/panes/updates/**settings**/**users**); **OpenIdConnect** iskeleti; **AspNetIdentity** gerçek `AddIdentity` + EF SQLite (`ZestIdentity`, `HostWiringComplete=true`) + seed `admin`/`editor`; `ClaimMappings`; canlı IdP CookieStub’ta gerekmez; Staff≠Audience OUT |
| **i18n / multi-site iskelet** | `IZestCultureContext` + `IZestSiteContext` (`AddZestSiteAndCulture` / `UseZestSiteAndCulture`); UI ≠ content kültür; hostname→site stub (`default` + `demo.localhost`); tam tenant shell / i18n marketplace yok |
| Admin host | Razor Area `/admin` layout + dashboard; **Sayfalar CRUD** (`/admin/pages`); ContentType stub (`/admin/content-types`); **Ürünler/Kategoriler/Projeler/Yazılar** (`/admin/products`, `/admin/productcategories`, **`/admin/projects`**, **`/admin/articles`**); **Pane/region** (`/admin/panes`); **Formlar + Gönderim kutusu** (`/admin/forms`, `/admin/forms/inbox?form=`); **Ayarlar** (`/admin/settings` — **site kimliği** `/admin/settings/site` brand/Organization/chrome + temalar `IZestThemeRegistry.SetActive` → **`IActiveThemeStore`/EF** + **`IZestSiteSettingsStore`/EF** overlay + widget enable/disable + **Kullanıcılar** CookieStub/Identity CRUD · OIDC teşhis); login; **SCSS renk kataloğu** + Tailwind utility + **DataTable**; `#zest-canvas` React island; PreviewHub (**imzalı kısa ömürlü** draft token; `Zest:PreviewToken`); `/admin/api/me|pages|content-types|catalog|panes|media|forms|updates|features|settings|users` |
| Public host | Live DynamicPage + tema zones + atanmış pane’ler (`/` → `home`, `/{slug}`) + **katalog discovery** `/urunler?q=&kategori=&sirala=` + `/urunler/{slug}` + **projeler** `/projeler` + `/projeler/{slug}` + **yazılar** `/yazi` + `/yazi/{slug}` + **`/teklif`** + **`/partner`** + **`/kvkk`** + **`/robots.txt`** + **`/sitemap.xml`** (+ proje/makale URL’leri) + OG/Twitter/canonical + **JSON-LD SSR** (Product/Article) + **breadcrumb chrome** + Header IA + KVKK band + perf/a11y MVP + `/_zest/*` + Content API + theme CSS; FloatingContact; draft yok |
| Widget paketleri | `IWidgetRenderingStrategy` + registry + enablement + templates + settings; builtin + `Callout`/`Hero`/`CategoryTiles`/`QuoteForm`/`TrustCounters`/`ProjectGallery` **0.2.0** (queryMode) /`ProductGrid` **0.2.0** / `SpecList`/`Faq`/`Testimonial` **0.1.0** (quote/name/role; sahte yıldız yok); marketplace yok |
| `packages/zest-canvas` | React 19 island **0.9.6** — autosave + revision + palette + **pattern inserter** (hero+tiles / katalog+CTA / FAQ+quote → draft) + drawer + registry (**testimonial** coexist) + undo/redo + media picker + DnD + PreviewHub; marketplace yok |
| **CI + NuGet pack** | GitHub Actions `.github/workflows/ci.yml` — PR/`master` push: restore→build→test; pack job nupkg artifact (push/feed **yok**); Admin kör auto-update **yok**; prod deploy **yok** |

## Ağaç

```text
.
├── .github/workflows/ci.yml      # restore/build/test + pack (no publish)
├── Directory.Build.props         # TFM + NuGet metadata (Version 0.1.0-preview.1)
├── README.md
├── codeislife.Zest.slnx
├── packages/zest-canvas/
├── recipes/
│   ├── baseline.zest.json        # markasız Harbor baseline 0.3.0 (katalog/proje/yazı stub)
│   └── usta-baseline.zest.json   # UstaYapi + panes + canvas stubs (manuel run)
└── src/
    ├── codeislife.Zest.Core/
    ├── codeislife.Zest.Core.Tests/
    ├── codeislife.Zest.Domain/
    ├── codeislife.Zest.Infrastructure/
    │   └── Persistence/          # EF DbContext, repos, migrations, ledger
    ├── codeislife.Zest.Web.Admin/
    │   ├── Areas/Admin/          # Razor shell + pages CRUD + canvas edit host
    │   ├── ClientApp/            # SCSS katalog + Tailwind utility + Vite (admin-core / DataTable)
    │   └── wwwroot/assets/       # admin-core + zest-canvas build çıktısı
    ├── codeislife.Zest.Web.Public/
    │   └── wwwroot/themes/       # default + harbor + ustayapi theme.css
    ├── Modules/
    │   ├── codeislife.Zest.Modules.Contents/
    │   ├── codeislife.Zest.Modules.Media/
    │   └── codeislife.Zest.Modules.Forms/
    ├── Themes/
    │   ├── codeislife.Zest.Theme.Default/
    │   ├── codeislife.Zest.Theme.Harbor/    # örnek ikinci tema
    │   └── codeislife.Zest.Theme.UstaYapi/  # müşteri teması — Galvaniz skin + FloatingContact
    └── Widgets/
        ├── codeislife.Zest.Widget.Callout/        # örnek paket
        ├── codeislife.Zest.Widget.Hero/           # hero-slideshow (CTA zorunlu → /teklif)
        ├── codeislife.Zest.Widget.CategoryTiles/  # category-tiles mozaik
        ├── codeislife.Zest.Widget.QuoteForm/      # quote-form (ürün prefıll + KVKK)
        ├── codeislife.Zest.Widget.TrustCounters/  # trust-counters (gerçek yuvalar)
        ├── codeislife.Zest.Widget.ProjectGallery/ # project-gallery
        ├── codeislife.Zest.Widget.ProductGrid/    # product-grid 0.2.0 (kartlar + queryMode)
        ├── codeislife.Zest.Widget.SpecList/       # spec-list (ürün detay özellik listesi)
        ├── codeislife.Zest.Widget.Faq/            # faq (sevkiyat/özel ölçü)
        └── codeislife.Zest.Widget.Testimonial/    # testimonial (quote/name/role; yıldız yok)
```

> Solution disk layout: Mehmet’in kök/`slnx` düzenine uyulur; agent `/src/` solution-folder eklemez / taşımaz (`/Modules/`, `/Themes/`, `/Widgets/`, `/tests/` solution-folder OK).

## Derleme

```bash
dotnet build codeislife.Zest.slnx
dotnet test src/codeislife.Zest.Core.Tests/codeislife.Zest.Core.Tests.csproj
```

### CI (GitHub Actions)

- Workflow: `.github/workflows/ci.yml`
- Tetik: `pull_request` + `push` → `master` (+ `workflow_dispatch`)
- Adımlar: `dotnet restore` → `build -c Release` → `test`
- Pack job: `dotnet pack` → `artifacts/nuget/*.nupkg` artifact upload — **nuget.org / feed push yok**, **prod deploy yok**
- Admin’den kör paket auto-update yok (update pipeline manuel kalır)

### NuGet pack iskeleti

Packable (`IsPackable=true`): Core, Domain, Infrastructure, Modules.*, Themes.*, Widgets.*  
Non-packable (varsayılan): Web.Admin, Web.Public, Core.Tests  

```bash
dotnet pack codeislife.Zest.slnx -c Release -o artifacts/nuget
```

Sürüm / metadata: `Directory.Build.props` (`Version` = `0.1.0-preview.1`). Publish adımı isteğe bağlı/manuel; CI yalnız dry-run + artifact.

Admin shell asset’leri (isteğe bağlı yeniden üretim):

```bash
cd src/codeislife.Zest.Web.Admin/ClientApp
npm install
npm run build
```

Canvas island:

```bash
cd packages/zest-canvas
npm install
npm run build
```

Hedef framework: `net11.0` (`Directory.Build.props`).

### Veritabanı (SQLite)

- Connection string: `ConnectionStrings:Zest` (varsayılan `Data Source=zest.db`; host’lar `../../zest.shared.db` paylaşır)
- Startup: EF `Database.Migrate()` + home/`iletisim` + ContentType `page`/`article`/`product`/`product-category`/`project` + örnek katalog (ürün/proje/makale) + Sidebar pane seed (`ZestDbInitializer`) — **EnsureCreated yok**, kör update-pipeline yok
- Yeni migration: `dotnet ef migrations add <Name> --project src/codeislife.Zest.Infrastructure --startup-project src/codeislife.Zest.Infrastructure --output-dir Persistence/Migrations`

### Medya blob (disk) + prod kurallar

- Host varsayılanı: `DiskBlobStorage` (`AddZestDiskBlobStorage` / `AddZestInfrastructure`)
- Yapılandırma: `Zest:BlobStorage:RootPath` (varsayılan `zest-blobs`; host’lar `../../zest-blobs` paylaşır)
- ImageSharp **WebP** thumb/medium varyantları aynı kök altında (`media/{id}/v/{thumb|medium}.webp`); S3 / bulut adaptörü yok
- On-demand regenerate: eksik varyantta `OpenContent` üretir; force için `POST /admin/api/media/{id}/regenerate?force=true`
- **Varyant disiplini:** galeri/grid → `thumbUrl`; hero/detay LCP → `mediumUrl` + `fetchpriority=high` / `loading=eager`; kartlar `loading=lazy`
- **Alt metin:** soft uyarı (`warnings: ["alt-text-recommended"]`, `altMissing`); opsiyonel hard gate `Zest:Media:RequireAlt=true` → görsel upload 400 (`alt-text-required`); mevcut varlıklar soft kalır; S3 yok
- Ürün PDF/video Public kancaları katalog detayda (`data-catalog-hook`)
- Stub/test: `InMemoryBlobStorage` (`AddZestInfrastructureStubs`)

### Disk backup

- Host varsayılanı: `DiskBackupService` (`AddZestDiskBackup` / `AddZestInfrastructure`)
- Yapılandırma: `Zest:Backup:RootPath` (varsayılan `zest-backups`; host’lar `../../zest-backups` paylaşır)
- Artifact’lar: `database/zest.db` + `blob/` (disk kopya) + `content/content-export.json` (pages/media/forms/content-types)
- Restore: SQLite `BackupDatabase` + blob dizin geri yükleme; pipeline failure yolunda otomatik
- Stub/test: `InMemoryBackupService` (`AddZestInfrastructureStubs`)

### Host ayar özeti (prod checklist · deploy yok)

| Anahtar | Host | Not |
|---------|------|-----|
| `ConnectionStrings:Zest` | Admin + Public | Paylaşılan SQLite (`../../zest.shared.db`) |
| `Zest:BlobStorage:RootPath` | Admin + Public | Disk medya kökü |
| `Zest:Backup:RootPath` | Admin | Update pipeline backup |
| `Zest:PreviewToken:SigningKey` | Admin | **Prod’da değiştir**; varsayılan non-Development’da startup uyarısı |
| `Zest:PreviewToken:LifetimeMinutes` | Admin | Varsayılan 30 |
| `Zest:Auth:Mode` | Admin | `CookieStub` (dev) → `OpenIdConnect` / `AspNetIdentity` |
| `Zest:Recipes:RootPath` / `ApplyOnStartup` | Admin + Public | Disk recipe; **ApplyOnStartup boş** (kör auto-apply yok) |

Recipe: `POST /_zest/recipes/baseline/run` (Harbor 0.3.0 — queryMode katalog + referanslar/icerik stub’ları) · `usta-baseline` müşteri örneği (zorunlu değil).

### Admin auth / prod IdP iskeleti

- Yapılandırma: `Zest:Auth` (`Mode`, `OpenIdConnect`, `AspNetIdentity`, `ClaimMappings`)
- **Varsayılan `Mode=CookieStub`** — cookie scheme `ZestAdminCookie` · login `/admin/account/login` form; canlı IdP credential **gerekmez**
- Capability string’ler (yüzey bazlı Authorize; tüm modlarda korunur):
  - `zest.edit` — sayfa draft CRUD · `zest.publish` — publish/unpublish
  - `zest.media` · `zest.forms` · `zest.content-types` · `zest.panes` · `zest.updates`
  - `zest.settings` — temalar + widget enable/disable · `zest.users` — kullanıcı list/davet/yetki
- Policy’ler: `ZestCanEdit` / `ZestCanPublish` / `ZestCanManageMedia` / `ZestCanManageForms` / `ZestCanManageContentTypes` / `ZestCanManagePanes` / `ZestCanRunUpdates` / `ZestCanManageSettings` / `ZestCanManageUsers`
- Stub hesaplar (CookieStub): `editor` (yüzeyler, publish/updates/settings/users yok), `publisher` (+publish), `admin` (tümü), `media` (yalnız medya — 403 smoke)
- Kullanıcı yönetimi: `/admin/settings/users` + `/admin/api/users` — CookieStub CRUD; OIDC’de IdP birincil (yazma kapalı); AspNetIdentity’de UserManager CRUD
- `GET /admin/api/me` — `authMode` + capability bayrakları + site/culture
- **OpenID Connect bağlama:** `Mode=OpenIdConnect` + `OpenIdConnect:Authority` + `ClientId` (+ opsiyonel `ClientSecret`); login GET → OIDC challenge; `ClaimMappings` ile role/group → `zest_*` permission; IdP zaten `zest_permission` basıyorsa passthrough
- **ASP.NET Identity host:** `Mode=AspNetIdentity` + `HostWiringComplete=true` → `AddZestAspNetIdentityStore` (`ZestIdentityDbContext` / `ZestIdentity` SQLite); seed `admin`/`Admin123!` · `editor`/`Editor123!` + `zest_permission`; `false` → startup hata (yarı-kimlik yok); CookieStub varsayılan
- **OUT:** canlı IdP zorunluluğu (CookieStub), Staff≠Audience full product, deploy/staging

### Site + culture context (iskelet)

- DI: `AddZestSiteAndCulture` (Infrastructure stubs ile birlikte) · middleware: `UseZestSiteAndCulture`
- Kültür: `tr-TR` (varsayılan) + `en-US`; çözümleme sırası `?culture=` → `Accept-Language` → site varsayılanı
- Site: `default` (catch-all) + `demo` (`demo.localhost`); `?site=` / `X-Zest-Site` override
- Teşhis: Public `GET /_zest/context`; Admin `GET /admin/api/me` site/culture alanları
- **OUT:** Orchard Shell / çok müşteri tek DB, içerik association runtime, UI resource marketplace

## Belgeler

MVP, agent rules ve mimari karar belgeleri **public repoda yoktur** (`docs/` gitignore’da). Kaynak: Project **Context** store (`docs/` + `zest-agent-rules/`).

Operatör **platform runbook** (markasız; recipe, katalog/proje/yazı, inbox, settings, WebP/alt, preview, SEO): Context `docs/zest-platform-operator-runbook.md` (Phase 7 madde 12). Müşteri örnekli Phase 5: `docs/usta-yapi-admin-content-runbook.md`.

## Her geliştirmede güncellenmesi gerekenler

Anlamlı her değişiklikten sonra bu checklist’i gözden geçir; dokunulan maddeleri aynı PR’da (ve Context `docs/`’ta) güncelle:

- [x] **README durum tablosu** — baseline 0.3.0 + platform runbook (Phase 7 madde 12)
- [x] **Context `docs/zest-phase-7.md`** — madde 11–12
- [x] **Context `docs/zest-platform-operator-runbook.md`** — markasız operatör runbook
- [x] **Module / theme / widget manifest** — dokunulmadı
- [x] **`Directory.Build.props` / TFM** — dokunulmadı (`net11.0` / `0.1.0-preview.1`)
- [ ] **`packages/zest-canvas` sürüm / giriş notu** — dokunulmadı (**0.9.6**)
- [x] **Breaking API / sözleşme** — baseline additive sayfalar; kör auto-apply yok
- [x] **Solution hijyeni** — `/src/` solution-folder yok
- [x] **Context Phase 7** — madde 12 handoff `internal/phase-7-operator-runbook.md`

## Notlar

- **Merge** ve **prod deploy** yalnızca Mehmet’in açık onayıyla.
- Agent otomatik merge/deploy yapmaz.
- Public repo; `docs/` gitignore’da — AI/docs Context’te tutulur.
