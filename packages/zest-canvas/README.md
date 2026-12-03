# @codeislife/zest-canvas

Zest page designer **React 19 island** (TypeScript + Vite + Zustand + `@dnd-kit`).

## Mount

Admin Razor host:

```html
<div id="zest-canvas" data-page-id="…"></div>
<script type="module" src="~/assets/zest-canvas.js"></script>
```

React yalnızca `#zest-canvas` üzerinde hydrate olur; Admin shell SPA değildir.

## v0.2.0 (island v1)

- Row → Cell → Widget modeli (Core DTO ile uyumlu)
- Temel DnD (widget sıralama / hücreler arası taşıma)
- Seçim + özellik paneli (heading / text / image stub)
- Yerel draft state (Save ≠ Publish; persist yok)
- **Yok:** widget marketplace, PreviewHub canlı senkron

## Komutlar

```bash
cd packages/zest-canvas
npm install
npm run build
```

Çıktı: `src/codeislife.Zest.Web.Admin/wwwroot/assets/zest-canvas.js` (+ CSS).
`emptyOutDir: false` — Admin `admin-core` asset’lerini silmez.

## Kurallar

Context: `docs/zest-agent-rules/05-canvas.md`
