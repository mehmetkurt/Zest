# Zest

**Zest**, **code is life** tarafından geliştirilen modüler CMS iskeletidir.

Bu depo bağımsız bir solution köküdür (`codeislife.Zest`). Projeler solution kökünde doğrudan yer alır; dış uygulama kaynaklarına bağlanmaz.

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

```text
.
├── Directory.Build.props
├── README.md
├── codeislife.Zest.slnx
├── codeislife.Zest.Core/
├── codeislife.Zest.Domain/
├── codeislife.Zest.Infrastructure/
├── codeislife.Zest.Web.Admin/
├── codeislife.Zest.Web.Public/
├── Modules/
│   ├── codeislife.Zest.Modules.Contents/
│   ├── codeislife.Zest.Modules.Media/
│   └── codeislife.Zest.Modules.Forms/
└── packages/zest-canvas/
```

## Derleme

```bash
dotnet build codeislife.Zest.slnx
```

Hedef framework: `net11.0` (`Directory.Build.props`).

## Belgeler

Agent / karar belgeleri Project Context’te tutulur (`docs/` bu repoda gitignore’dadır):

- MVP, agent-rules, referans analiz, admin FE — Cursor Project Context

## Her geliştirmede güncellenmesi gerekenler

Anlamlı her PR’da ilgili maddeleri gözden geçir:

- [ ] Durum tablosu (MVP iskelet / katmanlar)
- [ ] Ağaç / path’ler (`codeislife.Zest.slnx` ile uyumlu)
- [ ] Context `docs/` (agent-rules, MVP, mimari) senkron
- [ ] Manifest sözleşmeleri (`zest.module.json` / tema / widget)
- [ ] TFM / `Directory.Build.props`
- [ ] Canvas paket notu (`packages/zest-canvas`)
- [ ] Breaking API / host wiring notu

## Notlar

- **Prod deploy yok** — yalnızca Mehmet açık onayı.
- **Merge** yalnızca Mehmet açık onayı.
- `docs/` gitignore; belgeler Context’te yaşar.
