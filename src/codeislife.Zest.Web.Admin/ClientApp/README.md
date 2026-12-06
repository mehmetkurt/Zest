# Zest Admin ClientApp

Admin shell frontend yolu: **SCSS design catalog + Tailwind v4 utilities + TypeScript ES modules + Vite**.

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
- Shell modules: `datatable.ts` (`data-zest-datatable`), `form-builder.ts` · Media picker → `Modules.Media` SWA (M2)
- Stil: `styles/admin.scss` — `catalog/` renk + token kaynağı; `components/` shell/DataTable/CRUD; Tailwind utility köprüsü
- Canvas: `#zest-canvas` → `~/assets/zest-canvas.js` (React 19 island)
- Lazy page entries / api-client sonraki faz
