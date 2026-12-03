# @codeislife/zest-canvas

Zest page designer **React 19 island** (TypeScript + Vite + Zustand + `@dnd-kit` + SignalR PreviewHub).

## Mount — editor

Admin Razor host:

```html
<div
  id="zest-canvas"
  data-page-id="…"
  data-draft-token="…"
  data-preview-url="/admin/pages/…/preview?token=…"
  data-hub-url="/hubs/preview"></div>
<script type="module" src="~/assets/zest-canvas.js"></script>
```

## Mount — draft preview

```html
<div
  id="zest-preview"
  data-page-id="…"
  data-draft-token="…"
  data-hub-url="/hubs/preview"></div>
<script type="module" src="~/assets/zest-preview.js"></script>
```

React yalnızca bu düğümlerde hydrate olur; Admin shell SPA değildir.

## v0.3.0 (PreviewHub sync)

- SignalR `/hubs/preview` — `JoinPreviewAsync` / `PushDraftAsync` / `DraftUpdated`
- Editor draft push (debounce) → preview viewport
- `/admin/pages/{id}/preview` salt-okunur draft render
- **Yok:** widget marketplace, persist API, imzalı kısa ömürlü token

## v0.2.0 (island v1)

- Row → Cell → Widget modeli (Core DTO ile uyumlu)
- Temel DnD + seçim/özellik paneli
- Yerel draft state (Save ≠ Publish)

## Komutlar

```bash
cd packages/zest-canvas
npm install
npm run build
```

Çıktı: `wwwroot/assets/zest-canvas.js|css` + `zest-preview.js|css`.
`emptyOutDir: false` — Admin `admin-core` asset’lerini silmez.

## Kurallar

Context: `docs/zest-agent-rules/05-canvas.md`
