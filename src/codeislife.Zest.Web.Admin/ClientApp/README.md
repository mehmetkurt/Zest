# Zest Admin ClientApp

Admin shell frontend yolu: **Tailwind v4 + TypeScript ES modules + Vite**.

Full React Admin SPA değildir. Canvas ayrı `packages/zest-canvas` island olarak gelir.

## Komutlar

```bash
cd src/codeislife.Zest.Web.Admin/ClientApp
npm install
npm run build
```

Çıktı: `../wwwroot/assets/` (`admin-core.js`, `admin-core.css`).
`emptyOutDir: false` — `zest-canvas` asset’lerini silmez.

Canvas island ayrı paket:

```bash
cd packages/zest-canvas
npm install
npm run build
```

## Notlar

- Entry: `src/admin-core.ts` (progressive enhancement)
- Shell modules: `media-picker.ts`, `form-builder.ts` (`data-zest-form-builder`)
- Stil: `styles/admin.css` (`@import "tailwindcss"` + `@theme` brand token’ları)
- Canvas: `#zest-canvas` → `~/assets/zest-canvas.js` (React 19 island)
- Lazy page entries / api-client sonraki faz
