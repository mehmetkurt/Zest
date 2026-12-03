# Zest Agent Rules — 02 Modules / Features

## Paket adlandırma

- Proje: `codeislife.Zest.Modules.<Name>`  
- Namespace: `codeislife.Zest.Modules.<Name>`  
- Manifest: `zest.module.json` (EmbeddedResource veya Content copy)

## `zest.module.json` (minimum)

```json
{
  "id": "Zest.Contents",
  "name": "Contents",
  "version": "0.1.0",
  "requiresZest": ">=0.1.0",
  "dependencies": [],
  "description": "..."
}
```

## `IZestFeature` sözleşmesi

Her Feature:

1. Manifest okur / sağlar  
2. `ConfigureServices(IServiceCollection)` ile DI kaydı  
3. Opsiyonel: `Configure(IApplicationBuilder)` / endpoint map  
4. Yaşam döngüsü hook’ları (MVP’de no-op kabul)

## İlk Feature seti

| Id | Proje | Sorumluluk |
|----|-------|------------|
| `Zest.Contents` | Modules.Contents | Sayfa/canvas içerik, şema registry (sonra) |
| `Zest.Media` | Modules.Media | Medya = içerik + blob adapter |
| `Zest.Forms` | Modules.Forms | Form tanımları / gönderimler |

## Widget (Feature örneği)

- Ayrı paket: `codeislife.Zest.Widget.<Name>` + `zest.widget.json`  
- `IWidgetRenderingStrategy` + opsiyonel editor entry  
- AllowedParents / AllowInAreas (ileride)

## Kurallar

- Yeni özellik önce Feature veya mevcut Feature genişlemesi; host’a gömme.  
- Feature, Core sözleşmelerini kullanır; başka Feature’ın internal tipine bağlanma.  
- Cross-feature: public sözleşme veya domain event / MediatR.  
- Manifest `requiresZest` ve bağımlılıklar güncel tutulur.
