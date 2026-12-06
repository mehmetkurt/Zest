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
| `codeislife.Zest.Core` | Feature / Theme / Widget / **ControlPlane** / Canvas / Contents / ContentTypes / Seo / Update / Media / Forms / Auth / Localization / Sites sözleşmeleri |
| `codeislife.Zest.Domain` | Domain varlıkları (`DynamicPage`, `ContentTypeDefinition`, `MediaAsset`, `FormDefinition`/`FormSubmission`, Row/Cell/Widget, `PageRevision`) |
| `codeislife.Zest.Infrastructure` | Pluggable persistence (`Zest:Persistence:Provider` + `IZestPersistenceRegistrar`; EF **SQLite** + **PostgreSQL**/Npgsql; **MongoDB** document CMS), ContentType registry, pane assignment, update pipeline, ledger, **disk blob** (`DiskBlobStorage`), theme registry, recipe executor, widget strategies, **Public SEO** (OG/Twitter/canonical + sitemap/robots + **JSON-LD** Organization/Product/BreadcrumbList + breadcrumb chrome), site/culture context |
| `codeislife.Zest.Web.Admin` | Yönetim host (shell + canvas mount + hubs + medya picker + update tetik) |
| `codeislife.Zest.Web.Public` | Genel site host (tema + widget render + recipe teşhis) |
| `Modules.Contents` / `Media` / `Forms` / `Studio` / `PageBuilder` / `Payments` / `WidgetKit` | Feature paketleri + `zest.module.json`; Page Studio (`Zest.Studio`) birincil designer; PageBuilder legacy redirect |
| `Theme.Default` / `Theme.Harbor` / müşteri tema paketi | Tema paketleri + `zest.theme.json` (Default + Harbor örnek + isteğe bağlı müşteri) |
| `Widget.Callout` (örnek) / `Hero` / `CategoryTiles` / `QuoteForm` / `TrustCounters` / `ProjectGallery` / `ProductGrid` / `SpecList` / `Faq` / `Testimonial` | Widget paketleri + `zest.widget.json` + `IWidgetRenderingStrategy` |
| `codeislife.Zest.Core.Tests` | Manifest / lifecycle / Contents / ContentTypes / Media / Forms / Themes / Recipes / Widgets / Update / Persistence / Site+Culture birim testleri |

### Modules / Theme / Widget sözleşmeleri

- Feature: `IZestFeature` + gömülü `zest.module.json` (EmbeddedResource); alt tip `kind` (`base`/`payment`/`widget`) + `ZestBaseModule` / `ZestPaymentModuleBase` / `ZestWidgetModuleBase`
- Theme: `IZestTheme` + gömülü `zest.theme.json` (zones/assets); paketler `Themes/`
- Recipe: `IZestRecipe` / `IZestRecipeExecutor` + `*.zest.json` (baseline içerik/tema; marketplace yok)
- Widget: `IWidgetRenderingStrategy` + gömülü `zest.widget.json`; keşif `AddZestWidgetStrategiesFromAssemblies` / `AddZestWidgetStrategy<T>` / `AddZestWidgets` / `UseZestWidgets`; **markup şablon** `templates/widgets/{id}.html` (+ `.item` / partial) + tema override; **global** `zest.settings.json` (`IZestSettings` + EF overlay) widget defaults + **`chrome.brand` / `headerNav` / `footerNav` / `disclosureBand` / `organization` / `floatingContact`**
- Feature keşif: `AddZestFeaturesFromAssemblies` / `AddZestFeature<T>` / `AddZestFeatures`
- **Control Plane (CP0–CP9 + CPH + ZD remaining):** shared-CS · readiness · drain · tek migrator · schema/EMC preflight · metric gate iskelet · `deploy/nginx|systemd|k8s|releases` şablon · shared DP · releaseId log; marketplace / hot-swap / **prod deploy OUT**. **≠ canlı cutover** — [`Documentation/developer/control-plane.md`](Documentation/developer/control-plane.md)
- **Dinamik paket keşfi:** `ZestPackageAssemblyDiscovery` — host output + `plugins/` convention (`Modules.*` / `Widget.*` / `Theme.*`); `AddZestPackageStack(env, config)`; sabit Shared typeof listesi yok; process restart birincil
- Tema keşif: `AddZestThemes` / `AddZestTheme<T>` / `AddZestThemesFromAssemblies` / `UseZestThemes` + `IZestThemeRegistry.SetActive` (aktif Default; Harbor örnek; isteğe bağlı müşteri tema paketi; marketplace yok)
- Recipe: `AddZestRecipes` + `Zest:Recipes:RootPath` / `ApplyOnStartup` (boş = kör auto-apply yok)
- Yaşam döngüsü: Install → Activate → Drain → Deactivate → Retire (host `IHostedService` + `UseZestFeatures`)
- Public canvas: strategy registry → HTML; canvas FE registry ayrı kalır (tip id coexist); **widget marketplace yok**

### Durum (MVP iskelet)

| Parça | Durum |
|-------|--------|
| Feature host (`IZestFeature`, discovery/DI, lifecycle) | Gerçek wiring — Contents/Media/Forms/Studio/PageBuilder/Payments/WidgetKit Activate |
| **Module + Widget Control Plane** | **CP0–CP9 + CPH-DB0→X1 + ZD remaining** — shared-CS · ready DB/schema/warm-up · drain · tek migrator · `requiredSchemaVersion` + `schemaPhase` EMC · `IZestReleaseMetricGate` iskelet · `deploy/nginx\|systemd\|k8s\|releases/{id}` şablon · shared DP · releaseId log; hot-swap / **prod deploy OUT**. Canlı cutover operatör ([`blue-green-cutover.md`](Documentation/developer/blue-green-cutover.md) · [`observability-gates.md`](Documentation/developer/observability-gates.md)) |
| **Dinamik paket keşfi** | `ZestPackageAssemblyDiscovery` + host csproj glob (`Modules/*` · `Widgets/*` · `Themes/*`) · `plugins/` ALC (non-collectible); Admin=Public; Catalog hizalı; Shared typeof **yok** |
| **Modül alt tipleri** | `kind` + `IZestBaseModule` / `IZestPaymentModule` / `IZestWidgetModule`; `Zest.Payments.Stub` **0.1.0** + `Zest.WidgetKit` **0.1.0**; Theme Feature değil |
| **Page Studio Feature (opsiyonel)** | `Zest.Studio` **0.2.2** (display: **Page Studio** / Sayfa stüdyosu) — in-context immersive + **Website Edit** (sütun resize/presets · NestedRows · dirty/**Kaydet≠Yayınla** · Yayınla flush · Close `?zest_draft` · satır stil Public HTML · clipboard · Area · stil · medya · klavye · inline · snippet · tema ruhu · WYSIWYG · **Sitede Edit** · Public **`/admin/pages/open-studio`** slug köprüsü · cihaz · undo); Close; hub RCL + SWA; sticky CTA; shared canvas **0.10.19**; Odoo yalnız UX ilhamı (parity yok); legacy PageBuilder **0.3.1** → `/admin/studio`. Kullanıcı: [`Documentation/user/page-studio.md`](Documentation/user/page-studio.md) |
| Contents çekirdeği (`DynamicPage` Row/Cell/Widget) | Domain + `IPageDraftEditor` / `IPagePublisher` (Save ≠ Publish; **revision list/restore**); Admin shell `/admin/pages` liste+oluştur+edit (canvas) + `/admin/api/pages` (+ `/revisions`); Content `/api/pages/{slug}`; **EF SQLite kalıcı** |
| **ContentType registry + katalog** | `IContentTypeRegistry` + EF `ContentTypes` + JSON katalog; platform seed `page`; katalog CT (`article` / `product` / `product-category` / `project`) **Contents Feature** `IContentTypeSeedContributor` (**0.5.0**); `ICatalogStore` + EF `CatalogEntries`; Admin **birincil** `/admin/catalog/{alias}` Contents MVC (RCL + ApplicationPart; menü + tip-özel thin redirect; `ZestCatalogFieldKeys`) + `/admin/api/catalog`; Public `/urunler` + **`/projeler`** + **`/yazi`**; Content `/api/products*` + **`/api/projects*`** + **`/api/articles*`**; `product-grid` / `project-gallery` **queryMode**; full CPT / cart yok |
| Media kütüphanesi | **Disk** `IBlobStorage` + `IMediaLibrary` + **ImageSharp WebP** + Admin `/admin/media` picker + **alt envanter** (`?altMissing=1`); soft uyarı + opsiyonel **`RequireAlt`** / **`BlockPublishOnMissingAlt`**; `thumbUrl`/`mediumUrl`; EF SQLite; S3 yok |
| Forms runtime | `IFormRuntime` + `FormDefinition`/`FormSubmission`; Admin `/admin/forms` + builder UI (alan/adım/koşul) + **Gönderim kutusu** `/admin/forms/inbox?form=` (teklif/partner/iletisim filtre, DataTable) + `/admin/api/forms`; seed `iletisim` + **`teklif`** (telefon + KVKK) + **`partner`** (işbirliği şablonu, markasız); Public Content `GET/POST /api/forms/{slug}` + HTML `POST /teklif` + **`POST /partner`**; quote-form widget coexist; submit yalnızca görünür alanları doğrular; **outbound notify** Admin `/admin/settings/forms-notify` overlay + `Zest:Forms:Notify` (webhook/SMTP, best-effort); **EF SQLite kalıcı** |
| Theme (`IZestTheme`, Themes/ paketleri) | `Theme.Default` **0.3.0** (Header/Content/Footer/**Sidebar**; CSS SWA) + örnek `Theme.Harbor` **0.2.0** (Header/Content/**Aside**/Footer; SWA) + isteğe bağlı müşteri tema paketi (FloatingContact / markup override örnekleri); keşif/aktivasyon; **`IActiveThemeStore`** (EF `ActiveThemes` — Admin SetActive → Public restart-free); Public live HTML; marketplace yok |
| **Recipe / seed iskeleti** | `IZestRecipeCatalog` / `IZestRecipeExecutor` + **`recipes/baseline.zest.json` 0.3.0** (Harbor + home/katalog/ürün/proje/yazı/iletisim/kvkk stub’ları; product-grid queryMode / project-gallery / testimonial / spec-list) + opsiyonel müşteri baseline recipe; `theme`/`panes`/`content` adımları; Public `GET/POST /_zest/recipes`; kör auto-apply yok |
| **Global pane/region assignment** | `IPaneRegionAssignmentStore` + EF `PaneAssignments`; Admin `/admin/panes` + `/admin/api/panes`; Public render atanmış zone HTML (Content canvas birincil kalır); marketplace yok |
| Update/Backup pipeline | `IUpdatePipeline`: Preflight → **Disk** Backup (`DiskBackupService` / `Zest:Backup:RootPath` — DB+blob+content dosya) → Lock → Migrate(**EF ledger**) → Verify; Restore gerçek dosya; failure: Down/restore + quarantine; Admin `/admin/updates` + `/admin/api/updates/*` **manuel tetik**; kör auto-update yok |
| **Persistans DB** | Pluggable (`Zest:Persistence:Provider` = `Sqlite` \| `PostgreSql` \| `MongoDb`; `IZestPersistenceRegistrar`); **Sqlite + PostgreSQL** (EF `Migrate` + seed; ayrı migration set’leri) + **MongoDB** document CMS (`MongoPersistenceRegistrar` / `ZestMongoContext`, EF yok); Pages/Media/Forms/CT/Catalog/Panes/ActiveThemes/SiteSettings/FormsNotify/Ledger; EnsureCreated yok |
| **Content API ≠ Admin API** | Admin `MapZestAdminApi` → `/admin/api/*` (draft/publish/yönetim + catalog); Content `MapZestContentApi` → `/api/*` (live + products + **projects** + **articles**); marketplace yok |
| **Admin auth / IdP iskeleti** | Varsayılan CookieStub (`AddZestAdminAuth` / `Zest:Auth`); capability’ler (`zest.edit` ≠ `zest.publish` + media/forms/ct/panes/updates/**settings**/**users**); **OpenIdConnect** iskeleti + ClaimMappings teşhis; **AspNetIdentity** + **`IdentityStore`** seçici (`Relational` = EF Sqlite/Postgres · `Mongo` = custom document store) + password/lockout/seed hygiene + Users disable/reset; **Installation** (`Zest:Installation` Faz 0–8: overlay + gate + probe + **user-friendly wizard** `/admin/setup` + **otomatik process restart** `IZestProcessRestarter` + recipe hook + AllowReconfigure/export); marketplace/data-migration OUT; canlı IdP CookieStub’ta gerekmez; MFA/Staff≠Audience OUT |
| **i18n / multi-site iskelet** | Culture + association + **Admin siteler** (`/admin/settings/sites`); UI ≠ content; hostname→site stub (`default`/`demo`); Orchard Shell / i18n marketplace yok |
| Admin host | Razor Area `/admin` shell-only (Dashboard/Settings/Users/Auth/Installation/Updates + Pages canvas mount + CT/Panes/Media/Forms host MVC); **katalog UI** Contents Feature’da (`/admin/catalog/{alias}`); **headless menü** (nested expand/collapse + aktif/hover) + **nav bağımsız scroll** (sticky brand chrome + thin scrollbar) + **mobil sidebar drawer** (≤960px hamburger + safe-area + body scroll lock + focus/ESC + overlay; help sağ paneliyle karşılıklı kapanma) + **bağlamsal yardım**; operatör lead’leri sade; seed parola / medya picker demosu **Development**; login; **Light Able v1.2.0 vertical shell** (partials + sticky rail + micon/mtext/arrow; navy/gold/surface token; `tailwind.css` `@source` Razor + SCSS katalog; Bootstrap runtime yok) + DataTable; canvas island; PreviewHub; `/admin/api/*` |
| Public host | Live DynamicPage + tema zones + atanmış pane’ler (`/` → `home`, `/{slug}`) + **katalog discovery** `/urunler?q=&kategori=&sirala=` + `/urunler/{slug}` + **projeler** `/projeler` + `/projeler/{slug}` + **yazılar** `/yazi` + `/yazi/{slug}` + **`/teklif`** + **`/partner`** + **`/kvkk`** + **`/robots.txt`** + **`/sitemap.xml`** (+ proje/makale URL’leri) + OG/Twitter/canonical + **JSON-LD SSR** (Product/Article) + **breadcrumb chrome** + Header/Footer IA + KVKK band + perf/a11y MVP + `/_zest/*` + Content API + **theme/module CSS SWA** (`MapZestStaticAssets`); FloatingContact; draft yok |
| **Modül asset loader** | Ortak `assets[]` + surface `admin\|public\|both` + RCL SWA; catalog inject; pilots Media admin / Forms public / Callout public / Themes SWA (M6) / Studio admin+RCL (M7); Base/Widget/Payment package helpers; **seri kapalı** (M4/M5 sonraki) |
| Widget paketleri | `IWidgetRenderingStrategy` + registry + enablement + templates + settings; builtin + `Callout`/`Hero`/`CategoryTiles`/`QuoteForm`/`TrustCounters`/`ProjectGallery` **0.2.0** / `ProductGrid` **0.2.1** / `SpecList` / `Faq` **0.1.1** / `Testimonial` **0.1.1** (list Fields); marketplace yok |
| `packages/zest-canvas` | React 19 island **0.10.19** — Close `?zest_draft` + Yayınla flush + structure persist UX + properties selection clear + sütun resize + NestedRows + dirty/Kaydet≠Yayınla + clipboard + Area + stil/medya/klavye + inline + snippets + device + undo + WYSIWYG + C6; marketplace yok |
| **CI + NuGet pack** | GitHub Actions `.github/workflows/ci.yml` — PR/`master` push: restore→build→test; pack job nupkg artifact (push/feed **yok**); Admin kör auto-update **yok**; prod deploy **yok** |

## Ağaç

```text
.
├── .github/workflows/ci.yml      # restore/build/test + pack (no publish)
├── CONTRIBUTING.md               # geliştirici giriş + branch/PR
├── Directory.Build.props         # TFM + NuGet metadata (Version 0.1.0-preview.1)
├── Documentation/                # public-safe kullanıcı + developer rehberleri
│   ├── user/page-studio.md
│   └── developer/{local-run,control-plane,blue-green-cutover,observability-gates}.md
├── deploy/                       # nginx · systemd · k8s · releases/{id} şablon (prod deploy yok)
├── README.md
├── codeislife.Zest.slnx
├── packages/zest-canvas/
├── recipes/
│   ├── baseline.zest.json        # markasız Harbor baseline 0.3.0
│   └── …                         # opsiyonel müşteri baseline (manuel)
└── src/
    ├── codeislife.Zest.Core/          # + ControlPlane/
    ├── codeislife.Zest.Core.Tests/
    ├── codeislife.Zest.Domain/
    ├── codeislife.Zest.Infrastructure/
    │   └── Persistence/               # EF + Sqlite ContentRoot CS + Mongo
    ├── codeislife.Zest.Web.Admin/     # :5289 — shell + canvas + open-studio
    ├── codeislife.Zest.Web.Public/    # :5122 — live + Edit şeridi
    ├── Modules/                       # Contents Media Forms Studio PageBuilder Payments WidgetKit
    ├── Themes/                        # Default · Harbor · müşteri paketi örneği
    └── Widgets/                       # Callout Hero CategoryTiles QuoteForm …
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

### Veritabanı (pluggable persistence)

- Seçim: `Zest:Persistence:Provider` (`Sqlite` varsayılan/dev · `PostgreSql` · `MongoDb` first-class CMS) + `ConnectionStringName` (varsayılan `Zest`)
- Connection string: `ConnectionStrings:Zest` (Sqlite varsayılan `Data Source=../../zest.shared.db` — Admin∥Public ortak; göreli `Data Source` **ContentRoot**’a çözülür, process CWD’ye değil. Bare/mutlak per-host `…/Web.*/zest.db` boot’ta shared’e coerce; leftover `Web.Admin/zest.db` dosyası boot kırmaz; stale `shared-cms.fingerprint.json` legacy peer scrub. Postgres örn. `Host=…;Database=zest;Username=…;Password=…`; Mongo örn. `mongodb://localhost:27017/zest`)
- Registrar: `EfSqlitePersistenceRegistrar` · `EfPostgreSqlPersistenceRegistrar` (Npgsql) · `MongoPersistenceRegistrar` (MongoDB.Driver; Domain repos; EF `ZestDbContext` yok)
- Startup: EF `Database.Migrate()` + seed (`ZestDbInitializer`) **veya** Mongo indexes + aynı seed (`MongoZestInitializer`) — **EnsureCreated yok**, kör update-pipeline yok
- Migrations: Sqlite → `Persistence/Migrations`; Postgres → `Persistence/Migrations/PostgreSql` (`ZEST_EF_PROVIDER=PostgreSql dotnet ef migrations add … --context ZestDbContext --output-dir Persistence/Migrations/PostgreSql`); Mongo schema = indexes + ledger (EF migrate yok)
- AspNetIdentity: `Zest:Auth:IdentityStore` = `Relational` (EF Sqlite/Postgres; CMS Mongo iken Identity Sqlite’a düşer) · `Mongo` (custom `IZestAdminUserStore` + `adminUsers` collection)
- Smoke: Sqlite (`EfPersistenceTests`) · Postgres embedded (`PostgresPersistenceTests`) · Mongo EphemeralMongo (`MongoPersistenceTests`) · registrar/shared-CS (`DualProviderSmokeTests`)

### Admin + Public shared connection-string politikası

- **Aynı ad:** her iki host `ConnectionStrings:Zest` + `Zest:Persistence:Provider` / `ConnectionStringName` paylaşır (appsettings’te Sqlite → `../../zest.shared.db`, ContentRoot-relative; Installation overlay + memory guard her boot’ta legacy’yi shared’e yazar).
- **Aynı sunucu/DB:** Postgres ve Mongo’da Admin ile Public **aynı** connection string’i kullanmalı; aksi halde draft/live ayrışır. Public Studio CTA `open-studio?slug=` ile ID drift’te bile Admin draft’ı slug’dan açar.
- **Identity ayrı:** `ConnectionStrings:ZestIdentity` yalnız Admin; CMS Mongo + `IdentityStore=Relational` iken Identity Sqlite/Postgres dosya/DB’si CMS’ten bağımsız kalabilir.
- **Blob/Backup/DataDir** kökleri host’lar arasında paylaşılır (`../../zest-blobs`, `../../zest-backups`, `../../zest-data`).
- Rehber: [`Documentation/developer/local-run.md`](Documentation/developer/local-run.md).

### Medya blob (disk) + prod kurallar

- Host varsayılanı: `DiskBlobStorage` (`AddZestDiskBlobStorage` / `AddZestInfrastructure`)
- Yapılandırma: `Zest:BlobStorage:RootPath` (varsayılan `zest-blobs`; host’lar `../../zest-blobs` paylaşır)
- ImageSharp **WebP** thumb/medium varyantları aynı kök altında (`media/{id}/v/{thumb|medium}.webp`); S3 / bulut adaptörü yok
- On-demand regenerate: eksik varyantta `OpenContent` üretir; force için `POST /admin/api/media/{id}/regenerate?force=true`
- **Varyant disiplini:** galeri/grid → `thumbUrl`; hero/detay LCP → `mediumUrl` + `fetchpriority=high` / `loading=eager`; kartlar `loading=lazy`
- **Alt metin:** soft uyarı (`altMissing`); envanter `/admin/media?altMissing=1`; upload hard gate `RequireAlt`; publish soft/hard `BlockPublishOnMissingAlt`; mevcut varlıklar soft; PDF/video OUT; S3 yok
- Ürün PDF/video Public kancaları katalog detayda (`data-catalog-hook`)
- Stub/test: `InMemoryBlobStorage` (`AddZestInfrastructureStubs`)

### Disk backup (provider-aware)

- Host varsayılanı: `DiskBackupService` (`AddZestDiskBackup` / `AddZestInfrastructure`)
- Yapılandırma: `Zest:Backup:RootPath` (+ opsiyonel `Zest:Backup:Provider`; boşsa `Zest:Persistence:Provider`)
- Sqlite: `database/zest.db` (`BackupDatabase`) + `blob/` + `content/content-export.json`
- PostgreSql/Mongo: `database/logical-export.json` (+ `provider.json`) + blob + content; restore logical import
- Restore: provider stratejisi + blob; pipeline failure yolunda otomatik
- Stub/test: `InMemoryBackupService` (`AddZestInfrastructureStubs`)

### Host ayar özeti (prod checklist · deploy yok)

| Anahtar | Host | Not |
|---------|------|-----|
| `Zest:Installation:Mode` | Admin + Public | `Interactive` (varsayılan) · `Preconfigured` (boot → marker completed) |
| `Zest:Installation:DataDir` | Admin + Public | Paylaşılan `../../zest-data` (overlay + marker; D6) |
| `Zest:Installation:StatePath` | Admin + Public | Varsayılan `zest-installation.json` (DataDir altında) |
| `Zest:Installation:OverlayFileName` | Admin + Public | `appsettings.Installation.json` (AddJsonFile optional) |
| `Zest:Installation:AllowReconfigure` | Admin + Public | Varsayılan `false` |
| `Zest:Installation:SetupSecret` | Admin | Opsiyonel bootstrap (GET’te değer dönülmez) |
| `ZEST_INSTALLATION_COMPLETED` | Admin + Public | Env kanıtı (`1`/`true`/`yes`) → Preconfigured marker |
| `Zest:Persistence:Provider` | Admin + Public | `Sqlite` (dev) · `PostgreSql` · `MongoDb` (CMS first-class) |
| `Zest:Auth:IdentityStore` | Admin | `Relational` (EF Identity) · `Mongo` (document store); Mode=AspNetIdentity |
| `ConnectionStrings:Zest` | Admin + Public | Paylaşılan SQLite (`../../zest.shared.db`) veya mongodb:// |
| `Zest:BlobStorage:RootPath` | Admin + Public | Disk medya kökü |
| `Zest:Backup:RootPath` | Admin | Update pipeline backup |
| `Zest:PreviewToken:SigningKey` | Admin | **Prod’da değiştir**; varsayılan non-Development’da startup uyarısı |
| `Zest:PreviewToken:LifetimeMinutes` | Admin | Varsayılan 30 |
| `Zest:Auth:Mode` | Admin | `CookieStub` (dev) → `OpenIdConnect` / `AspNetIdentity` |
| `Zest:Auth:AspNetIdentity:Provider` | Admin | Opsiyonel `Sqlite`/`PostgreSql`; boşsa `Zest:Persistence:Provider` |
| `ConnectionStrings:ZestIdentity` | Admin | Identity EF (Sqlite dosya veya Postgres CS) |
| `Zest:Recipes:RootPath` / `ApplyOnStartup` | Admin + Public | Disk recipe; **ApplyOnStartup boş** (kör auto-apply yok) |

Recipe: `POST /_zest/recipes/baseline/run` (Harbor 0.3.0 — queryMode katalog + referanslar/icerik stub’ları) · opsiyonel müşteri baseline (zorunlu değil).

### Admin auth / prod IdP iskeleti

- Yapılandırma: `Zest:Auth` (`Mode`, `OpenIdConnect`, `AspNetIdentity`, `ClaimMappings`)
- **Varsayılan `Mode=CookieStub`** — cookie scheme `ZestAdminCookie` · login `/admin/account/login` form; canlı IdP credential **gerekmez**
- Capability string’ler (yüzey bazlı Authorize; tüm modlarda korunur):
  - `zest.edit` — sayfa draft CRUD · `zest.publish` — publish/unpublish
  - `zest.media` · `zest.forms` · `zest.content-types` · `zest.panes` · `zest.updates`
  - `zest.settings` — temalar + widget enable/disable · `zest.users` — kullanıcı list/davet/yetki
- Policy’ler: `ZestCanEdit` / `ZestCanPublish` / `ZestCanManageMedia` / `ZestCanManageForms` / `ZestCanManageContentTypes` / `ZestCanManagePanes` / `ZestCanRunUpdates` / `ZestCanManageSettings` / `ZestCanManageUsers`
- Stub hesaplar (CookieStub): `editor` (yüzeyler, publish/updates/settings/users yok), `publisher` (+publish), `admin` (tümü), `media` (yalnız medya — 403 smoke)
- Kullanıcı yönetimi: `/admin/settings/users` + `/admin/api/users` — CookieStub/Identity CRUD + disable (`POST .../enabled`) + şifre reset (Update); OIDC’de IdP birincil (yazma kapalı)
- `GET /admin/api/me` — `authMode` + capability bayrakları + site/culture
- **OpenID Connect bağlama:** `Mode=OpenIdConnect` + `OpenIdConnect:Authority` + `ClientId` (+ opsiyonel `ClientSecret`); login GET → OIDC challenge; `ClaimMappings` ile role/group → `zest_*` permission; IdP zaten `zest_permission` basıyorsa passthrough
- **ASP.NET Identity host:** `Mode=AspNetIdentity` + `HostWiringComplete=true` + `IdentityStore` seçici → `Relational`: `AddZestAspNetIdentityStore` (EF Sqlite/PostgreSQL) · `Mongo`: `AddZestMongoAdminUserStore` (document); password/seed hygiene; Users Aç/Kapat; CookieStub varsayılan
- **Installation (Faz 0–8 COMPLETE):** overlay + Preconfigured + gate + probe + wizard + recipe hook + test/docs + **AllowReconfigure** + **config export** (secret maskeli) + provider-değişim uyarısı; teşhis `/admin/settings/installation`
- **OUT:** canlı IdP zorunluluğu (CookieStub), MFA marketplace, Staff≠Audience full product, deploy/staging; otomatik Sqlite→Postgres/Mongo taşıma

### Site + culture context (iskelet)

- DI: `AddZestSiteAndCulture` (Infrastructure stubs ile birlikte) · middleware: `UseZestSiteAndCulture`
- Kültür: `tr-TR` (varsayılan) + `en-US`; UI: `?culture=` → `Accept-Language` → site varsayılanı; içerik: `?content-culture=` (yalnız `IsContentCulture`)
- Association: `IZestContentCultureAssociationStore` — slug↔culture (ör. EN `privacy`→ lookup `kvkk`); Public `/{slug}` · `/urunler/{slug}` · Content `/api/pages|products/{slug}`
- Site: `default` (catch-all) + `demo` (`demo.localhost`); `?site=` / `X-Zest-Site` override
- Admin: `/admin/settings/sites` + `GET/PUT /admin/api/settings/sites/{id}` — ad/hostname/kültür edit; Id/IsDefault sabit; hostname çakışması reddedilir
- Teşhis: Public `GET /_zest/context` (+ associations); Admin `GET /admin/api/me` site/culture/association
- **OUT:** Orchard Shell / çok müşteri tek DB / tenant marketplace, i18n resource marketplace

## Belgeler

| Yer | İçerik |
|-----|--------|
| [`Documentation/`](Documentation/) | **Public-safe** son kullanıcı + developer rehberleri (git’te) |
| [`CONTRIBUTING.md`](CONTRIBUTING.md) | Branch/PR, local green, kırmızı çizgiler |
| [`Documentation/user/page-studio.md`](Documentation/user/page-studio.md) | Studio açma · Sitede Edit · Kaydet ≠ Yayınla |
| [`Documentation/developer/local-run.md`](Documentation/developer/local-run.md) | Admin **:5289** · Public **:5122** · shared CS |
| [`Documentation/developer/control-plane.md`](Documentation/developer/control-plane.md) | CP0–CP9 + CPH + ZD remaining · **≠ canlı cutover** |
| [`Documentation/developer/blue-green-cutover.md`](Documentation/developer/blue-green-cutover.md) | Immutable releases + proxy cutover şablon |
| [`Documentation/developer/observability-gates.md`](Documentation/developer/observability-gates.md) | Metric gate iskelet · rollback runbook |
| [`deploy/`](deploy/) | nginx · systemd · k8s · releases **şablon only** |

Derin agent rules / plan / audit (`docs/` **gitignore**) Context store’da kalır; README ve `Documentation/` Context path’lerine link vermez — public-safe özetler repoda tutulur.

## Her geliştirmede güncellenmesi gerekenler

Anlamlı her değişiklikten sonra bu checklist’i gözden geçir; dokunulan maddeleri **aynı PR’da** güncelle (`Documentation/` + gerekirse Context):

- [x] **README durum tablosu** — Page Studio · CP0–9 + CPH + ZD remaining · deploy/k8s|releases
- [x] **`CONTRIBUTING.md` + `Documentation/`** — kullanıcı + developer git dokümantasyon sistemi
- [x] **`Documentation/user/page-studio.md`** — Studio / Sitede Edit / Kaydet≠Yayınla
- [x] **`Documentation/developer/local-run.md`** — :5289 / :5122 · shared CS · SharedCms fingerprint scrub
- [x] **`Documentation/developer/control-plane.md`** — CP0–CP9 + CPH + ZD-K8s/EMC/OTel/Rel
- [x] **Module + Widget Control Plane / ZD** — remaining parity iskelet; canlı cutover OUT  
- [x] **Dinamik paket keşfi** — `ZestPackageAssemblyDiscovery` · glob · `plugins/`; Shared typeof kaldırıldı  
- [x] **Page Studio / open-studio** — Public slug köprüsü (#156)  
- [x] **Shared Admin/Public DB notu** — ContentRoot-relative Sqlite + CPH-DB0  
- [x] **Context agent-rules / audit** — ZD remaining plan + audit matrisi (Context)  
- [ ] **`Directory.Build.props` / TFM** — dokunulmadı  
- [ ] **Solution hijyeni** — dokunulmadı  
- [x] **`packages/zest-canvas` sürüm** — **0.10.19** (structure persist / Yayınla flush / Close `?zest_draft`)  
- [x] **Module manifest** — Studio **0.2.2** Page Studio (Yayınla flush + stil Public)  
- [x] **`deploy/`** — k8s probes · immutable releases · metric/EMC iskelet

## Notlar

- **Local green** PR’lar merge edilir; merge sonrası feature branch silinir.
- **Prod deploy** yalnızca ürün sahibinin açık onayıyla; agent otomatik deploy yapmaz.
- Public repo; `docs/` gitignore — Context. Public özetler → `Documentation/` + `CONTRIBUTING.md`.
- Branch: `feature/` · `bug/` · `chore/` — **`cursor/` öneki yok**.
