# Zest Agent Rules — 05 Canvas

## Model (koru)

```text
DynamicPage → Row → Cell → Widget (+ nest)
Draft / Published / Archived + PageRevision
```

Composer: **A — serbest canvas** birincil. Region/Block Grid canvas’ın yerine geçmez.

## UI yığını

| Parça | Seçim |
|-------|--------|
| Designer | React 19 + TypeScript + Vite island |
| State | Zustand veya ince Redux Toolkit |
| DnD | `@dnd-kit` (veya eşdeğeri) |
| Preview | SignalR `PreviewHub` + draft token + iframe/viewport |
| RTE | TipTap veya TinyMCE (widget bazlı) |
| CSS | Tailwind v4 + canvas tokens |

## Editör kuralları

- **Save ≠ Publish**  
- Autosave / revision  
- Undo/redo (React fazında)  
- edit ≠ publish yetki ayrımı  
- Widget: manifest + config schema + render strategy

## Mount

```html
<div id="zest-canvas" data-page-id="…"></div>
```

Razor sayfa iskeleti host’ta; React yalnızca bu düğümde.

## MVP vs sonra

| MVP | Sonra |
|-----|--------|
| Sözleşme tipleri + mount + PreviewHub stub | DnD, palette, drawer, canlı preview |
| `zest.widget.json` şema dokümanı | Gerçek widget paketleri |

## Yapma

- Saf Blazor canvas birincil  
- Vanilla JS’i uzun vadeli canvas olarak büyütme  
- Shell’i canvas bundle’ına gömme
