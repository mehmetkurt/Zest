# Zest Agent Rules — 01 Architecture

## Hedef mimari

```text
Zest/
├── src/
│   ├── codeislife.Zest.Core/           # sözleşmeler, Feature/Theme/Migration
│   ├── codeislife.Zest.Domain/         # varlıklar, domain kurallar
│   ├── codeislife.Zest.Infrastructure/ # EF, blob, dış adaptörler
│   ├── codeislife.Zest.Web.Admin/      # Razor shell + canvas mount + hubs
│   ├── codeislife.Zest.Web.Public/     # tema + widget render
│   └── Modules/                        # Feature paketleri
└── packages/                           # zest-canvas, widget-sdk, tokens (FE)
```

İleride (zorunlu değil şimdi): Application (CQRS/MediatR), ContentApi, AdminApi, Themes/, recipes/.

## Katman kuralları

| Katman | Yapabilir | Yapamaz |
|--------|-----------|---------|
| Core | Arayüz, DTO sözleşme, manifest modelleri | EF, HTTP, UI |
| Domain | Entity, value object, domain event | Infrastructure referansı |
| Infrastructure | EF, blob, mail, lock implementasyonu | UI / Razor view business |
| Modules.* | Feature kaydı, kendi entity/handler, widget | Host’a sıkı bağ (yalnızca sözleşmeler) |
| Web.Admin | Shell, island mount, Admin API | Domain kurallarını view’da |
| Web.Public | Theme zones, widget strategy host | Admin-only servisler |

## Feature modeli

- Orchard-tarzı **keşfedilebilir Feature**: `IZestFeature` + `zest.module.json`.  
- Yaşam döngüsü: Install → Activate → Update → Deactivate → Uninstall (stub → gerçek).  
- Bağımlılıklar manifest’te; host dependency-order ile yükler.  
- Genişleme: DI + MediatR/behavior; prosedürel global hook yok.

## Theme modeli

- `IZestTheme` + zones (Header/Content/Footer + genişletilebilir pane).  
- Canvas sayfa gövdesi Content zone’da; global chrome theme’de.  
- Tema iş mantığı barındırmaz (Application/Feature sınırı).

## API ayrımı

- **Admin API** — kimlikli yönetim, draft, publish.  
- **Content API** — yayınlanmış içerik okuma (ileride).  
- Aynı controller’da karıştırma.

## Referans sentez (ne alınır)

- Orchard: Feature, ince host, Recipe fikri  
- Squidex/Cofoundry: şema + AutoUpdate/ledger  
- Piranha/Awesome: Razor shell + editor island + SignalR  
- Ghost/WP/Joomla: Content≠Admin, draft, preflight/backup  

Ayrıntı: [`../zest-cms-reference-analysis.md`](../zest-cms-reference-analysis.md).
