# Zest

**Zest**, **code is life** tarafından geliştirilen modüler CMS iskeletidir.

Bu depo bağımsız bir solution köküdür (`codeislife.Zest`). Usta Yapı (`ustayapi`) uygulamasından ayrılmıştır; `src/UstaYapi.*` buraya taşınmaz.

## Naming

| Kavram | Değer |
|--------|--------|
| Şirket | `code is life` |
| Ürün / CMS | `Zest` |
| Root namespace / solution | `codeislife.Zest` |
| Solution dosyası | `codeislife.Zest.slnx` |

## MVP iskelet

| Parça | Durum |
|-------|--------|
| Feature host (`IZestFeature`, `AddZestFeatures`) | Sözleşme + Contents/Media/Forms stub |
| Theme (`IZestTheme`, Default theme zones) | Sözleşme + stub |
| Update/Backup (`IMigrationLedger`, preflight, backup) | Arayüz + in-memory/no-op |
| Admin host | Feature wiring, `/admin`, canvas mount, `PreviewHub` |
| Public host | Feature + theme zone stub |
| `packages/zest-canvas` | React island placeholder |

## Katmanlar

| Proje | Rol |
|-------|-----|
| `codeislife.Zest.Core` | Feature / Theme / Canvas / Update / Media sözleşmeleri |
| `codeislife.Zest.Domain` | Domain varlıkları |
| `codeislife.Zest.Infrastructure` | Stub implementasyonlar (ledger, blob, theme) |
| `codeislife.Zest.Web.Admin` | Yönetim host |
| `codeislife.Zest.Web.Public` | Genel site host |
| `Modules.Contents` / `Media` / `Forms` | Feature paketleri + `zest.module.json` |

## Ağaç

``
.
├── Directory.Build.props
├── README.md
├── codeislife.Zest.slnx
├── docs/
├── packages/zest-canvas/
└── src/
    ├── codeislife.Zest.Core/
    ├── codeislife.Zest.Domain/
    ├── codeislife.Zest.Infrastructure/
    ├── codeislife.Zest.Web.Admin/
    ├── codeislife.Zest.Web.Public/
    └── Modules/
        ├── codeislife.Zest.Modules.Contents/
        ├── codeislife.Zest.Modules.Media/
        └── codeislife.Zest.Modules.Forms/
``

## Derleme

``bash
dotnet build codeislife.Zest.slnx
``

Hedef framework: `net11.0` (`Directory.Build.props`).

## Belgeler

- MVP: `docs/zest-mvp.md`
- Agent rules: `docs/zest-agent-rules/` (her Zest işinde oku)
- Referans: `docs/zest-cms-reference-analysis.md`
- Admin FE: `docs/zest-admin-frontend-tech.md`

## Notlar

- **Prod deploy yok** — yalnızca Mehmet açık onayı.
- Usta Yapı `src/` bu depoda yoktur.