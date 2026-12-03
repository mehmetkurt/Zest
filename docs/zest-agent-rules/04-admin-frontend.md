# Zest Agent Rules — 04 Admin Frontend

**Karar:** [`../zest-admin-frontend-tech.md`](../zest-admin-frontend-tech.md)

## İki yüzey

| Yüzey | Stack | Ne için |
|-------|--------|---------|
| **Shell** | Razor Area `/admin` + Tailwind v4 + TypeScript ES modules (Vite) | CRUD, settings, listeler, medya picker kabuğu |
| **Canvas** | React 19 + TS + Vite island + SignalR preview | Page designer |

## Kurallar

1. Admin’i **tek SPA’ya çevirme**.  
2. Index/DataTable/Settings’i erken React’e taşıma — ROI düşük.  
3. Ortak: design tokens, api-client/CSRF, Vite toolchain.  
4. Shell: SSR Razor + progressive enhancement (hydrate-all değil).  
5. Canvas: yalnızca `#zest-canvas` (veya eşdeğeri) üzerinde mount.  
6. **Blazor / Angular / Vue shell yok**; Lit yalnızca ileride property-editor SDK.

## Davranış referansları (yeniden inşa)

- `_AdminLayout`, özel DataTable ruhu, api-client, media-picker  
- Brand: navy/gold + Outfit (Zest token’larına taşınabilir)  
- Her şey bu depo altında yeniden inşa edilir; dış uygulamadan dosya taşıma yok

## Vite

- Shell entry: `admin-core` + lazy page entries  
- Canvas entry: ayrı chunk `zest-canvas.js`  
- NuGet/Feature paketleri editor asset gömebilir (EmbeddedResource dist)
