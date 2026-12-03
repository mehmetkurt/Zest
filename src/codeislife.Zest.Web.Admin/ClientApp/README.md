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

## Notlar

- Entry: `src/admin-core.ts` (progressive enhancement)
- Stil: `styles/admin.css` (`@import "tailwindcss"` + `@theme` brand token’ları)
- Lazy page entries / api-client sonraki faz
