# Zest — İlk MVP kapsamı

**Tarih:** 2026-12-03 (Europe/Istanbul)  
**Marka:** **Zest** CMS · şirket **code is life** (tamamı küçük)  
**Namespace / solution:** `codeislife.Zest`  
**Kök:** repo `Zest/` (mevcut Usta `src/` **dokunulmaz**)  
**Kaynaklar:** [`zest-cms-reference-analysis.md`](./zest-cms-reference-analysis.md) · [`zest-admin-frontend-tech.md`](./zest-admin-frontend-tech.md) · PR #64 scaffold  
**Agent kuralları:** [`zest-agent-rules/`](./zest-agent-rules/) — her Zest işinde zorunlu

---

## 1. Kısa hüküm

İlk MVP, çalışan Usta CMS’in kopyası değil: **modüler host sözleşmeleri + boş Feature paketleri + Admin/Public stub + tema yüzeyi** ile yeşil build. Canvas React island, SignalR preview, draft≠live ve update/backup **sözleşme ve iskelet seviyesinde** yer alır; tam ürün davranışı sonraki fazlarda.

| | |
|--|--|
| **IN** | Feature/Module host sözleşmesi, Theme sözleşmesi, Contents/Media/Forms Feature stub’ları, Admin Web host stub (Razor/TW/Vite yolu hazır), Public host stub, canvas island mount noktası + preview hub stub, migration/backup disiplin iskeleti |
| **OUT** | Mevcut `src/UstaYapi.*` taşıma/bağlama, prod deploy, multi-tenant, full React Admin SPA, Blazor canvas, kör self-update, gerçek medya transform, tam page-builder UI |

---

## 2. Marka ve naming

| Kavram | Değer |
|--------|--------|
| Şirket | `code is life` |
| Ürün | `Zest` |
| Root namespace | `codeislife.Zest` |
| Solution | `Zest/codeislife.Zest.slnx` |
| Feature paketleri | `codeislife.Zest.Modules.<Name>` |
| Widget paketleri (sonra) | `codeislife.Zest.Widget.<Name>` |
| Manifest | `zest.module.json` / `zest.widget.json` / `zest.theme.json` |

---

## 3. MVP modül / Feature yüzeyi

### 3.1 Host sözleşmeleri (Core)

- `IZestFeature` — Id, Version, Dependencies, Install/Activate/Deactivate hooks (stub)
- `IZestModuleManifest` + `zest.module.json` şema (minimum alanlar)
- Feature registry / host discovery (assembly scan veya explicit registration)
- DI extension: `AddZestFeature<T>()` / host `UseZestFeatures()` stub

### 3.2 Boş Feature paketleri

| Feature | MVP içeriği | Sonraki |
|---------|-------------|---------|
| **Contents** | Manifest + `IZestFeature` stub; canvas sayfa modeli için placeholder tipler | DynamicPage Row/Cell/Widget, draft/revision |
| **Media** | Manifest + stub; `IBlobStorage` arayüz iskeleti | Kütüphane, picker, transform |
| **Forms** | Manifest + stub | Form builder / submissions |

### 3.3 Theme sözleşmesi

- `IZestTheme` + `zest.theme.json` (zones/panes, assets)
- Default theme stub (boş layout zones: Header / Content / Footer)
- Canvas gövde birincil; pane/region **yan ürün** (MVP’de sözleşme + boş zone listesi)

---

## 4. Admin frontend (MVP)

Karar belgesi: [`zest-admin-frontend-tech.md`](./zest-admin-frontend-tech.md).

| Yüzey | MVP |
|-------|-----|
| **Shell** | Razor Area `/admin` stub layout; Tailwind v4 + Vite yolu dokümante / iskelet; CRUD yok |
| **Canvas island** | `#zest-canvas` mount div + React/Vite paket klasör stub (`packages/zest-canvas` veya Admin wwwroot entry placeholder) |
| **Preview** | SignalR `PreviewHub` stub route (`/hubs/preview`); gerçek viewport senkronu sonraki faz |
| **API** | Admin ≠ Content ayrımı dokümante; Minimal API stub endpoint(ler) opsiyonel |

**Alınmaz (MVP):** Full React Admin SPA, Blazor, Angular/Vue shell, Lit-first backoffice.

---

## 5. Canvas shell (MVP)

| Parça | IN (iskelet) | OUT (sonra) |
|-------|--------------|-------------|
| Veri modeli | Row/Cell/Widget sözleşme tipleri (Core/Domain) | Tam editor, DnD, undo/redo |
| Mount | Razor sayfa + `#zest-canvas` | React 19 island bundle |
| Preview | Hub stub + draft token arayüzü | iframe + canlı SignalR |
| Widget | Manifest şema dokümanı | `IWidgetRenderingStrategy` implementasyonları |

Composer modeli: **A (serbest canvas)** birincil; global pane **D** yanına (sözleşme).

---

## 6. Host’lar

| Host | MVP |
|------|-----|
| `codeislife.Zest.Web.Admin` | Feature registration, admin root, canvas mount stub, PreviewHub map |
| `codeislife.Zest.Web.Public` | Feature registration, public root, theme zone stub |

Her iki host da Modules.* referanslarını korur; `dotnet build Zest/codeislife.Zest.slnx` yeşil.

---

## 7. Update / migration / backup disiplini (MVP iskelet)

Referans: analysis §7.

```text
Preflight → Backup(DB+blob stub) → Lock → Migrate(ledger) → Verify → Unlock
         ↘ failure: Down veya restore + quarantine
```

MVP’de:

- `IMigrationLedger` / version entry stub
- `IUpdatePreflight` stub
- `IBackupService` arayüz (no-op veya in-memory)
- **Kör auto-update yok**; dağıtım NuGet/CI; prod deploy yalnızca Mehmet onayı

---

## 8. Solution hedef ağacı (MVP sonrası)

```text
Zest/
├── Directory.Build.props
├── README.md
├── codeislife.Zest.slnx
├── packages/                    # frontend (canvas, tokens) — stub OK
└── src/
    ├── codeislife.Zest.Core/          # Feature/Theme/Migration sözleşmeleri
    ├── codeislife.Zest.Domain/
    ├── codeislife.Zest.Infrastructure/
    ├── codeislife.Zest.Web.Admin/
    ├── codeislife.Zest.Web.Public/
    └── Modules/
        ├── codeislife.Zest.Modules.Contents/
        ├── codeislife.Zest.Modules.Media/
        └── codeislife.Zest.Modules.Forms/
```

İleride: `Zest.Application`, `ContentApi`, `AdminApi`, Themes/, recipes/ — MVP zorunlu değil.

---

## 9. Net IN / OUT

### IN (bu MVP)

1. Belgeler: bu dosya + `zest-agent-rules/*` + preferences satırı  
2. Core: Feature, Theme, Migration/Backup arayüzleri  
3. Contents / Media / Forms: `IZestFeature` + `zest.module.json`  
4. Admin + Public host: feature host wiring, stub endpoints/hub  
5. Canvas mount + PreviewHub stub  
6. Yeşil `dotnet build`; PR açık; **merge yok**; **deploy yok**

### OUT

- Mevcut Usta `src/` herhangi bir değişiklik  
- Prod/staging deploy, otomatik merge  
- Tam canvas React UI, medya pipeline, form runtime  
- Multi-site/tenant, i18n runtime, Lit marketplace  
- Admin’den kör self-update  
- YesSql, event sourcing zorunluluğu, Angular/WebForms/Blazor canvas  

---

## 10. Başarı kriterleri

- [x] MVP + agent rules belgeleri Context `docs/` altında  
- [x] `Zest/` scaffold sözleşmelerle genişletildi  
- [x] `dotnet build Zest/codeislife.Zest.slnx` başarılı (0 uyarı)  
- [x] PR açık (#65), Mehmet onayı beklenir; merge/deploy yok  
- [x] `src/UstaYapi.*` diff’te yok  

---

## 11. Çapraz linkler

- [`zest-cms-reference-analysis.md`](./zest-cms-reference-analysis.md)  
- [`zest-admin-frontend-tech.md`](./zest-admin-frontend-tech.md)  
- [`zest-agent-rules/00-overview.md`](./zest-agent-rules/00-overview.md)  
- Mutlak: `/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/docs/zest-mvp.md`
