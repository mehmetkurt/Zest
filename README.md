# Zest

**Zest**, **code is life** tarafından geliştirilen modüler CMS iskeletidir.

| Kavram | Değer |
|--------|--------|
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
| `codeislife.Zest.Core` | Feature / Theme / Canvas / Contents / Update / Media sözleşmeleri |
| `codeislife.Zest.Domain` | Domain varlıkları (`DynamicPage`, Row/Cell/Widget, `PageRevision`) |
| `codeislife.Zest.Infrastructure` | Stub implementasyonlar (ledger, blob, theme) |
| `codeislife.Zest.Web.Admin` | Yönetim host (shell + canvas mount + hubs) |
| `codeislife.Zest.Web.Public` | Genel site host (tema + widget render) |
| `Modules.Contents` / `Media` / `Forms` | Feature paketleri + `zest.module.json` |
| `codeislife.Zest.Core.Tests` | Manifest / lifecycle / Contents draft≠live birim testleri |

### Modules / Theme sözleşmeleri

- Feature: `IZestFeature` + gömülü `zest.module.json` (EmbeddedResource)
- Theme: `IZestTheme` + `zest.theme.json` (widget için `zest.widget.json`)
- Keşif: `AddZestFeaturesFromAssemblies` / `AddZestFeature<T>` / `AddZestFeatures`
- Yaşam döngüsü: Install → Activate → Deactivate (host `IHostedService` + `UseZestFeatures`)

### Durum (MVP iskelet)

| Parça | Durum |
|-------|--------|
| Feature host (`IZestFeature`, discovery/DI, lifecycle) | Gerçek wiring — Contents/Media/Forms Activate |
| Contents çekirdeği (`DynamicPage` Row/Cell/Widget) | Domain + `IPageDraftEditor` / `IPagePublisher` (Save ≠ Publish); in-memory store |
| Theme (`IZestTheme`, Default theme zones) | Sözleşme + stub |
| Update/Backup (`IMigrationLedger`, preflight, backup) | Arayüz + in-memory/no-op |
| Admin host | Razor Area `/admin` layout + dashboard; Tailwind v4 + Vite; `#zest-canvas` React island; `PreviewHub` stub; `/admin/api/features` |
| Public host | Feature discovery + theme zone stub; activate state |
| `packages/zest-canvas` | React 19 island v1 — Zustand + `@dnd-kit` temel DnD/edit (0.2.0); marketplace / PreviewHub senkron yok |

## Ağaç

```text
.
├── Directory.Build.props
├── README.md
├── codeislife.Zest.slnx
├── packages/zest-canvas/
└── src/
    ├── codeislife.Zest.Core/
    ├── codeislife.Zest.Core.Tests/
    ├── codeislife.Zest.Domain/
    ├── codeislife.Zest.Infrastructure/
    ├── codeislife.Zest.Web.Admin/
    │   ├── Areas/Admin/          # Razor shell + pages/edit canvas host
    │   ├── ClientApp/            # Tailwind v4 + Vite (admin-core)
    │   └── wwwroot/assets/       # admin-core + zest-canvas build çıktısı
    ├── codeislife.Zest.Web.Public/
    └── Modules/
        ├── codeislife.Zest.Modules.Contents/
        ├── codeislife.Zest.Modules.Media/
        └── codeislife.Zest.Modules.Forms/
```

> Solution disk layout: Mehmet’in kök/`slnx` düzenine uyulur; agent `/src/` solution-folder eklemez / taşımaz.

## Derleme

```bash
dotnet build codeislife.Zest.slnx
dotnet test src/codeislife.Zest.Core.Tests/codeislife.Zest.Core.Tests.csproj
```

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

## Belgeler

MVP, agent rules ve mimari karar belgeleri **public repoda yoktur** (`docs/` gitignore’da). Kaynak: Project **Context** store (`docs/` + `zest-agent-rules/`).

## Her geliştirmede güncellenmesi gerekenler

Anlamlı her değişiklikten sonra bu checklist’i gözden geçir; dokunulan maddeleri aynı PR’da (ve Context `docs/`’ta) güncelle:

- [x] **README durum tablosu** — Canvas island v1: React 19 + DnD/edit (`@codeislife/zest-canvas` 0.2.0)
- [x] **Context `docs/zest-mvp.md` IN/OUT** — canvas island v1 (temel DnD); marketplace/PreviewHub OUT
- [x] **Context `docs/zest-agent-rules/`** — `05-canvas` island v1 notu
- [ ] **Module / theme manifest** — Contents/Media/Forms sürüm veya açıklama
- [ ] **`Directory.Build.props` / TFM** — framework, Company/Product metadata veya ortak props notu
- [x] **`packages/zest-canvas` sürüm / giriş notu** — 0.2.0; mount `#zest-canvas` + `zest-canvas.js`
- [ ] **Breaking API / sözleşme** — bu PR’da C# API kırılması yok
- [x] **Solution hijyeni** — disk `/src/` taşıması yok; yeni solution-folder eklenmedi

## Notlar

- **Merge** ve **prod deploy** yalnızca Mehmet’in açık onayıyla.
- Agent otomatik merge/deploy yapmaz.
- Public repo; `docs/` gitignore’da — AI/docs Context’te tutulur.
