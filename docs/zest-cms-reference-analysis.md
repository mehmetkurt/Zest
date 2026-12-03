# Zest CMS — açık kaynak referans analizi (birleşik)

**Tarih:** 2026-12-03 (Europe/Istanbul)  
**Marka:** **Zest** CMS · şirket **code is life**  
**Namespace hedefi:** `codeislife.Zest` (yalnızca mimari; kod yazılmadı)  
**Kapsam:** **16** açık kaynak CMS · salt okunur · mevcut Usta Yapı / Zest koduna dokunulmadı  
**İçerik:** Mimari eksenler · update/backup/paket kontrolü · **frontend/canvas designer teknoloji önerisi**  
**Not:** Eski ayrı canvas belgesi stub’a indirildi → [`zest-cms-frontend-canvas-analysis.md`](./zest-cms-frontend-canvas-analysis.md)  
**Admin shell teknoloji kararı:** [`zest-admin-frontend-tech.md`](./zest-admin-frontend-tech.md) (Razor shell vs React canvas island)

---

## 1. Kısa hüküm

Zest’in yolu drop-in CMS almak değil: **Usta Yapı canvas page-builder + typed domain + Clean Architecture/CQRS** korunur; referanslardan **paket yüzeyi, yaşam döngüsü, yetki, medya, draft≠live, API ayrımı, güvenli update/backup** ve **modern canvas UI yığını** alınır.

| Rol | CMS | Neden |
|-----|-----|--------|
| En zengin .NET haritası | **OrchardCore** | Feature, Type/Part/Field, Shell/Tenant, Recipe, GQL/OpenAPI |
| Headless / şema | **Squidex** | App≈tenant, Schema, asset store, REST+GraphQL, app backup |
| Draft/publish + gömme | **Cofoundry** | Versiyonlama, Custom Entity, AutoUpdate; canvas drop-in değil |
| Block Grid / modern backoffice | **Umbraco 19** | Lit 3 + UUI; Block Grid≈page-builder; Angular terk |
| Manager ada + preview | **Piranha** | Razor shell + Vue island + SignalR preview; edit≠publish |
| Pane / paket / export | **DNN** | Skin pane, zip+manifest, SPA host, Site Export/Import |
| ExtCore dilimleri | **Platformus** | Extension + permission metadata + Culture/Dictionary |
| Klasik site motoru | **NetCoreCMS**, **sio.core** | Modül yaşam döngüsü, zone/zip, kültür (eski stack) |
| React island örneği | **Awesome-CMS-Core** | Razor + React hydrate (EOL; kalıp) |
| Typed page type | **KalikoCMS** | Code-first + AllowedTypes + WorkingCopy (EOL) |
| Placeholder paket | **C1** | zip + install.xml (WebForms; taban değil) |
| Eklenti/durum makinesi | **WordPress** | Registry, draft≠live, attachment, upgrader+rollback |
| ACL / global region | **Joomla** | edit≠publish, module position, preupdate |
| API / kimlik | **Ghost** | Content≠Admin API, 3 kimlik, knex integrity |
| Dual-frame ilham | **LyniconANC** | Collator; Fair Source / eski stack |

**Frontend özeti:** Canvas modeli (Row/Cell/Widget) korunur. Kabuk **Razor Admin**; designer **React 19 + TypeScript + Vite** island; preview **SignalR**; widget **manifest + strategy**. Ayrıntı §8–§10; Admin shell kararı → [`zest-admin-frontend-tech.md`](./zest-admin-frontend-tech.md).

---

## 2. Kaynak envanteri

### 2.1 İlk 10

| CMS | Stack (özet) | Kaynak rapor |
|-----|--------------|--------------|
| OrchardCore | .NET 11, YesSql, Feature/Module | `internal/orchardcore-cms-architecture-zest.md` |
| Squidex | .NET 10 + Angular, CQRS/ES | `internal/squidex-cms-architecture-zest.md` |
| Cofoundry | .NET 10, region/block | `internal/cofoundry-cms-zest-analizi.md` |
| Platformus | .NET 8, ExtCore 9, OODM | `internal/platformus-cms-architecture-zest.md` |
| NetCoreCMS | netcoreapp2.0 (2018) | `internal/netcorecms-architecture-zest.md` |
| sio.core | ASP.NET Core 2.2 + AngularJS → Mixcore | `internal/sio-core-zest-analiz.md` |
| LyniconANC | ~Core 2.x, Fair Source | `internal/lyniconanc-zest-analizi.md` |
| WordPress | PHP | `internal/wordpress-zest-lessons.md` |
| Joomla | PHP 6.x | `internal/joomla-zest-dersleri.md` |
| Ghost | Node monorepo | `docs/ghost-cms-zest-dersleri.md` |

### 2.2 Ek 6 (canvas/UI odaklı)

| CMS | Stack (özet) | Kaynak rapor |
|-----|--------------|--------------|
| Umbraco 19 | .NET 11, Lit 3 + UUI, Block Grid | `internal/umbraco-zest-analiz.md` |
| Piranha 12 | net8/9, Razor + Vue 2 + SignalR | `internal/piranha-zest-analiz.md` |
| DNN 10 | .NET 10 SDK, PersonaBar, Pane/skin | `internal/dnn-zest-analiz.md` |
| Awesome-CMS-Core | .NET 2.2, React 16 island | `internal/awesome-cms-core-zest-analiz.md` |
| C1-CMS-Foundation | net48 WebForms, TinyMCE placeholder | `internal/c1-cms-zest-analiz.md` |
| KalikoCMS.Core | ASP.NET 4.5, typed page type | `internal/kaliko-zest-analiz.md` |

Usta canvas haritası: `internal/cms-page-builder-architecture-map.md`

---

## 3. Karşılaştırmalı eksen matrisi (özet 10)

Açıklama: ● güçlü · ◐ kısmi · ○ zayıf/yok

| Eksen | Orchard | Squidex | Cofoundry | Platformus | NetCoreCMS | sio.core | Lynicon | WP | Joomla | Ghost |
|-------|---------|---------|-----------|------------|------------|----------|---------|----|--------|-------|
| Modül/plugin | ● | ● | ● | ● | ● | ◐ | ◐ | ● | ● | ● |
| İçerik modeli | ● | ● | ● | ● | ◐ | ◐ | ◐ | ● | ◐ | ◐ |
| Draft≠live | ● | ● | ● | ○ | ◐ | ● | ◐ | ● | ● | ● |
| Canvas page builder | ◐ | ○ | ○ | ○ | ○ | ○ | ○ | ◐ | ○ | ○ |
| Admin | ● | ● Angular | ◐ AJ | ● | ● | ◐ AJ | ◐ | ● | ● | ● |
| Tema | ● | ○ | ○ | ○ | ● | ● | ○ | ● | ● | ● |
| Medya | ● | ● | ● | ◐ | ◐ | ● | ◐ | ● | ● | ● |
| Auth tanecik | ● | ● | ● | ● | ● | ◐ | ◐ | ● | ● | ● |
| Multi-site | ● | ● | ○ | ○ | ○ | ○ | ○ | ● | ○ | ◐ |
| i18n | ● | ● | ◐ | ● | ◐ | ● | ◐ | ● | ● | ◐ |
| Public API | ● | ● | ○ | ○ | ○ | ● | ○ | ● | ● | ● |
| Paketleme | ● | ● | ● | ● | ◐ | ◐ | ● | ● | ● | ● |
| Update/backup | ◐ | ● | ● | ○ | ◐ | ◐ | ○ | ● | ● | ● |

**Ek 6 (UI):** Umbraco ● Block Grid + Lit · Piranha ◐ region/block + Vue/SignalR · DNN ○ pane · Awesome ○ React island (canvas yok) · C1/Kaliko ○.

**Okuma:** Canvas-first kalırsa operasyon/paket WP/Joomla/Ghost/Orchard’tan; şema/yayın Squidex/Cofoundry/Umbraco’dan; UI ada mimarisi Piranha/Awesome/Umbraco’dan. Region/slot modelleri canvas’ın **yerine geçmez**, yanına global pane olarak eklenir.

---

## 4. Eksen bazında ortak çıkarımlar

### 4.1 Modül / plugin

Keşfedilebilir paket + yaşam döngüsü + açık genişleme noktası.

- Manifest: Orchard Feature, NetCoreCMS `Module.json`, WP header, Joomla XML, Ghost `package.json`, DNN `.dnn`, Umbraco `umbraco-package`.
- Yaşam döngüsü: Install → Activate → Update → Deactivate → Uninstall (+ WP recovery).
- İnce host: Orchard / Ghost / Squidex / Umbraco / Piranha.
- Olay ≠ filtre (WP action/filter → DI + MediatR behavior).

**Zest:** `codeislife.Zest.*.Module` NuGet + `zest.module.json`; widget bu sözleşmenin bir örneği.

### 4.2 İçerik modeli

1. Typed + region/block — Cofoundry, Piranha, Kaliko, sio  
2. Şema-driven — Squidex, Orchard, Umbraco Document Type, WP CPT  
3. **Canvas** — Zest Row/Cell/Widget; WP blocks; Umbraco Block Grid (şema-first yakın)

**Zest:** Canvas birincil; yanına ContentType/Taxonomy/Meta registry (EF + JSON katalog).

### 4.3 Admin

Ayrı `/admin`; list chrome standardı; Visual Editor canvas’ı tamamlar. AngularJS alınmaz. Modern yollar: Lit (Umbraco), Vue/React island (Piranha/Awesome), ayrı SPA (Ghost/Squidex).

### 4.4 Tema / layout

Theme zones / nav locations / **DNN Pane** / Joomla module position → global header/footer. Child theme: product ≠ customer skin. Ghost GScan → aktivasyon validator. Canvas gövde; pane yan ürün.

### 4.5 Medya

Medya = içerik (WP attachment) + blob adapter (Ghost/Squidex). Transform gate; kütüphane+picker; ImageSharp/Skia plugin.

### 4.6 Auth

Rol ≠ yetenek; **edit ≠ publish** (Joomla, Piranha, WP). Ghost: Staff ≠ Member ≠ Integration. Umbraco: User ≠ Member.

### 4.7 Multi-site

Orchard Shell / Squidex App / WP Multisite / Umbraco Domain+root / Piranha Site+hostname. Erken “çok müşteri tek DB” tuzağından kaçın (Joomla dersi).

### 4.8 i18n

UI çevirisi ≠ içerik yerelleştirme. Associations / field partition / culture satırları.

### 4.9 API

**Content API ≠ Admin API** (Ghost, Squidex, Umbraco Delivery vs Management).

### 4.10 Paketleme / solution layout

```text
codeislife.Zest/
├── Directory.Packages.props
├── src/
│   ├── Zest.Framework/
│   ├── Zest.Contracts/
│   ├── Zest.Domain/
│   ├── Zest.Application/
│   ├── Zest.Modules.*/
│   ├── Zest.ContentApi/
│   ├── Zest.AdminApi/
│   ├── Zest.Admin.Web/          # Razor shell
│   ├── Zest.Web/ veya Themes/
│   └── Host/
├── packages/                    # zest-canvas, widget-sdk (frontend)
├── recipes/
└── tests/
```

---

## 5. Zest’e taşınabilir ilkeler (öncelikli)

| Öncelik | İlke | Referanslar |
|---------|------|-------------|
| P0 | Draft ≠ live + revision/autosave | WP, Cofoundry, Orchard, Piranha, Umbraco |
| P0 | Medya = içerik + blob + transform + picker | WP, Ghost, Squidex, Joomla |
| P0 | edit ≠ publish | Joomla, Piranha, WP |
| P0 | Canvas Row/Cell/Widget modelini koru | Zest / Usta |
| P1 | Modül manifest + yaşam döngüsü + recovery | Orchard, NetCoreCMS, WP, DNN |
| P1 | ContentType registry (canvas yanında) | WP CPT, Orchard, Squidex, Umbraco |
| P1 | Global region/pane + assignment | Joomla, DNN, NetCoreCMS |
| P1 | Content API ≠ Admin API | Ghost, Squidex, Umbraco |
| P1 | Migration ledger + distributed lock | Cofoundry, Orchard, Ghost |
| P1 | Preflight + rollback + integrity | Joomla, WP, Ghost |
| P1 | Canvas UI: TS + Vite + React island + SignalR preview | Awesome, WP, Piranha (§8–§10) |
| P2 | Capability / permission string | WP, Squidex, Platformus |
| P2 | Staff ≠ Audience ≠ Integration | Ghost, Umbraco User/Member |
| P2 | i18n domains + associations | WP, Joomla, Squidex |
| P2 | Recipe/seed + widget/tema validator | Orchard, Ghost GScan |
| P2 | App/site backup (DB+blob) | Squidex, Orchard Deployment, DNN Export |
| P3 | Tenant/Shell | Orchard, Squidex, WP |
| P3 | Pattern/blueprint inserter | WP, Umbraco |
| P3 | Lit property-editor SDK (marketplace) | Umbraco |

---

## 6. Bilinçli alınmayacaklar

| Alma | Neden |
|------|--------|
| YesSql / zorunlu event sourcing | EF + MediatR yeterli |
| AngularJS / WebForms | EOL |
| Prosedürel global hook çorbası | DI + açık arayüzler |
| Temada iş mantığı | Application sınırı |
| Platformus OODM / Lynicon Fair Source taban | UX/lisans |
| Erken native multi-site | Karmaşıklık |
| Squidex Angular-only / headless-only zorunluluğu | Zest SSR+canvas |
| Umbraco’yu drop-in Zest yapmak | Document-type dünyası |
| Piranha Vue 2 / BS4 yığını olduğu gibi | EOL yakını |
| Saf Blazor canvas birincil | DnD ekosistem riski |
| Kör auto-update | Preflight/rollback şart |
| Yalnızca SQL “backup” | Blob/event kaçmasın |

---

## 7. Güncelleme, yedekleme ve paket değişim kontrolü

### 7.1 CMS başına özet (ilk 10 + notlar)

| CMS | Paket güncelleme | Şema migration | Rollback | Backup | Integrity |
|-----|------------------|----------------|----------|--------|-----------|
| OrchardCore | NuGet/feature | DataMigrationManager | zayıf Down | Deployment export/import | feature deps |
| Squidex | Docker + IPlugin path | Migrator + lock | fail exception; app restore | **App Backup** + handlers | Version.json, corrupt check |
| Cofoundry | NuGet; startup AutoUpdate | UpdatePackage + history | lock/503 | ops/SQL | startup validators + dist lock |
| Platformus | NuGet | SQL scripts | manuel | yok | SemVer host |
| NetCoreCMS | zip+restart | IModuleMigration Up/Down | arayüz var | yok | NccVersion |
| sio.core | tema zip + NuGet | EF Migrations | EF Down | tema zip | IsInit |
| LyniconANC | NuGet | schema admin | içerik Versioner | yok | module blocked |
| WordPress | WP_Upgrader + auto-update | dbDelta | **dosya rollback** | geçici kopya | md5, imza, recovery |
| Joomla | com_joomlaupdate + updatesites | installer SQL | bakım/önceki set | preupdate varsayımı | **preupdate check** |
| Ghost | tarball/CLI/hosted | knex-migrator up/down | knex rollback | hosted backup flag | schema integrity CI |

**Ek 6:** Umbraco RuntimeLevel Upgrade + package migrations (tam site backup yok) · Piranha EF `Migrate()` (backup/preflight yok) · DNN LocalUpgrade + kategorili Site Export/Import + extension backup · C1 UpgradePackage/install.xml · Kaliko/Awesome zayıf ops.

### 7.2 Ortak kalıplar

1. Kod/paket güncellemesi ≠ şema migration  
2. Version ledger (DB)  
3. Dependency-ordered updates  
4. Distributed lock / single-flight  
5. Preflight (uyumluluk, imza, schema hash)  
6. Rollback: dosya geri sar · migration down · yedekten restore  
7. Backup = DB + blob + içerik export  
8. RequiresHost / GScan / update XML uyumluluk sözleşmesi  

### 7.3 Zest update boru hattı

```text
[Release] NuGet codeislife.Zest.* + Host image
  → [Preflight] RequiresZest / deps / widget-tema validator
  → [Backup] DB + blob + content export
  → [Lock] distributed AutoUpdate lock
  → [Migrate] versioned Up (ledger)
  → [Verify] integrity / smoke
  → success: release lock
  → failure: Down veya restore + quarantine
```

Çekirdek dağıtım **NuGet + CI/CD**; admin’den kör self-update ilk fazda şart değil. Migration ledger + preflight + backup **zorunlu**.

---

## 8. Frontend / canvas — bugünkü taban ve composer modelleri

### 8.1 Usta Yapı / Zest çıkış noktası

| Katman | Durum |
|--------|--------|
| Model | `DynamicPage` → Row → Cell → Widget (+ nest); Draft/Published/Archived; `PageRevision` |
| Admin UI | Razor Admin + **vanilla JS** page-builder modülleri |
| Widget | DI `IWidgetRenderingStrategy` (~10) |
| Preview | Client viewport; SignalR hub yok |
| Medya | Upload+WebP; kütüphane picker zayıf |
| Build | Tailwind v4; JS maintainability borcu |

Ürün modeli doğru; UI yığını ölçek/DX için modernleşmeli.

### 8.2 Composer modelleri

```text
A) Serbest canvas (Zest / WP Gutenberg)     ← Zest birincil
B) Şema-first grid (Umbraco Block Grid)
C) Region + block list (Piranha / Cofoundry)
D) Template + pane/placeholder (DNN / Joomla / C1 / NetCoreCMS)
```

| İhtiyaç | Karar |
|---------|--------|
| Serbest row/col/span | **A’yı koru** |
| Global header/footer | **D’yi canvas yanına ekle** (pane) |
| Tip güvenli alanlar | Widget config + opsiyonel typed regions |
| Canlı preview | SignalR veya `/preview` route |

### 8.3 Admin UI stack karşılaştırması

| Yığın | Kim | Zest |
|-------|-----|------|
| Vanilla JS | Usta bugün | Kısa vadeli köprü |
| **React island** | Awesome, WP, DNN örnek | **Birincil canvas önerisi** |
| Vue island | Piranha (→ Vue 3) | Güçlü alternatif |
| Lit / WC | Umbraco, DNN Stencil | Extension/property editor |
| Angular / AngularJS | Squidex / Cofoundry | Canvas için hayır / EOL |
| Blazor | — | Basit CRUD opsiyonel; canvas birincil değil |
| Razor shell | Piranha, Awesome, Zest | **Kabuk kalsın** |
| WebForms | C1, Kaliko, DNN chrome | Alınmaz |

---

## 9. Editör DX, widget contract, preview, asset pipeline

### 9.1 Editör DX

Save≠Publish · draft/revision · SignalR viewport preview · undo/redo · pattern/blueprint inserter · standart list chrome.

### 9.2 Widget contract

1. **Manifest** — id, version, category, icon, RequiresZest, permissions  
2. **Config schema** — typed/JSON Schema + validation  
3. **Render strategy** — `IWidgetRenderingStrategy` + opsiyonel React/Lit editor entry  

```text
codeislife.Zest.Widget.<Name>/
  zest.widget.json
  Config/*.cs
  Editor/          # opsiyonel Vite entry
  Views/
  Assets/
```

AllowedParents / AllowInAreas (Kaliko, Umbraco).

### 9.3 Preview

Piranha: iframe + PreviewHub · Umbraco: preview app · Zest bugün: client CSS → hub ile tamamlanmalı.

### 9.4 Asset pipeline

Vite tek standart · EmbeddedResource dist (NuGet) · island mount (`#zest-canvas`) · CSS variables + Tailwind · `IBlobStorage` + transform.

---

## 10. Net teknoloji önerisi (`codeislife.Zest`)

### 10.1 Karar

| Katman | Seçim |
|--------|--------|
| Canvas veri modeli | Mevcut Row/Cell/Widget JSON |
| Admin kabuğu | Razor Areas `/admin` |
| Canvas designer | **React 19 + TypeScript + Vite** island |
| Durum | Zustand veya ince Redux Toolkit |
| DnD | `@dnd-kit` (veya eşdeğeri) |
| Preview | **SignalR PreviewHub** + draft token |
| Widget eklentisi | Manifest + React *veya* Lit entry |
| RTE | TipTap veya TinyMCE (widget bazlı) |
| CSS | Tailwind v4 + canvas tokens |
| API | Admin MediatR/Minimal API; Content≠Admin ayrımı |
| Blazor | Yalnızca basit CRUD (isteğe bağlı) |
| Vue 3 | Alternatif A (ekip tercihi) |
| Lit-first backoffice | Alternatif B (uzun vadeli marketplace) |

### 10.2 Hedef mimari (frontend)

```text
Host
├── /admin/*              Razor shell
│   └── /admin/pages/{id} → Zest.Canvas (React island)
├── /hubs/preview         SignalR
├── /api/admin/...
└── /                     public Razor + widget strategies

packages/
├── zest-canvas/
├── zest-widget-sdk/
└── zest-preview-bridge/
```

### 10.3 Göç yolu (plan; kod yok)

1. Vite+TS ile mevcut page-builder JS paketle  
2. Typed store + undo/redo testleri  
3. React bileşenlerine parçala (palette, grid, drawer)  
4. SignalR preview; edit≠publish toolbar  
5. `zest.widget.json` + medya picker  
6. Global pane/region  
7. İsteğe bağlı Lit property-editor SDK  

---

## 11. Referans kullanım rehberi

1. Omurga: Orchard Feature + ince host + Recipe  
2. Şema katmanı: Squidex / WP CPT / Umbraco Element Types → EF registry  
3. Yayın güveni: Cofoundry + WP + Piranha draft/revision  
4. Operasyon UX: Joomla ACL/regions + WP list/media + DNN pane  
5. API/kimlik: Ghost + Umbraco User/Member  
6. Medya: Ghost/Squidex adapter + WP attachment  
7. Update/backup: Cofoundry AutoUpdate + Ghost integrity + Squidex backup + WP/Joomla preflight  
8. Canvas UI: React island + SignalR (Awesome/Piranha/WP); Umbraco Lit registry ilham  
9. Klasik kalıplar (ikincil): Platformus, NetCoreCMS, sio, C1, Kaliko  
10. Lynicon: yalnızca Collator/dual-frame  

---

## 12. Sonuç

Başarılı CMS sentezi: **ince host + keşfedilebilir paketler + sert sözleşmeler + draft≠live + medya birinci sınıf + Content≠Admin API + güvenli update/backup + modern canvas ada UI**.

**Zest:** Canvas’ı koru; Razor kabuk; **TypeScript + Vite + React island** designer; SignalR preview; manifest’li widget/Feature NuGet’ler; Orchard harita, WP/Joomla/Ghost operasyon+update, Squidex/Cofoundry şema+yayın+AutoUpdate, Umbraco/Piranha/DNN çağdaş .NET UI/paket referansı.

---

## Ek — rapor çapraz bağlantıları

**Bu belge (tek ana):**  
`/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/docs/zest-cms-reference-analysis.md`

**Stub (eski canvas dosyası):**  
`/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/docs/zest-cms-frontend-canvas-analysis.md`

**Admin frontend teknoloji:**  
`/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/docs/zest-admin-frontend-tech.md`  
**Usta Admin stack kanıtı:**  
`/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/internal/ustayapi-admin-frontend-stack.md`

**Internal / docs kaynakları:**  
- `internal/orchardcore-cms-architecture-zest.md`  
- `internal/squidex-cms-architecture-zest.md`  
- `internal/cofoundry-cms-zest-analizi.md`  
- `internal/platformus-cms-architecture-zest.md`  
- `internal/netcorecms-architecture-zest.md`  
- `internal/sio-core-zest-analiz.md`  
- `internal/lyniconanc-zest-analizi.md`  
- `internal/wordpress-zest-lessons.md`  
- `internal/joomla-zest-dersleri.md`  
- `docs/ghost-cms-zest-dersleri.md`  
- `internal/umbraco-zest-analiz.md`  
- `internal/piranha-zest-analiz.md`  
- `internal/dnn-zest-analiz.md`  
- `internal/awesome-cms-core-zest-analiz.md`  
- `internal/c1-cms-zest-analiz.md`  
- `internal/kaliko-zest-analiz.md`  
- `internal/cms-page-builder-architecture-map.md`
