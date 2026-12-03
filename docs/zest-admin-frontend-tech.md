# Zest — Admin frontend teknoloji kararı

**Tarih:** 2026-12-03 (Europe/Istanbul)  
**Marka:** **Zest** CMS · **code is life** · `codeislife.Zest`  
**Kapsam:** Admin shell (nav, formlar, datatable, settings, media picker) vs Canvas designer island  
**Kaynaklar:**  
- [`docs/zest-cms-reference-analysis.md`](./zest-cms-reference-analysis.md) (16 CMS + canvas §8–§10)  
- [`internal/ustayapi-admin-frontend-stack.md`](../internal/ustayapi-admin-frontend-stack.md) (Usta Yapı salt okuma)  
**Kod:** dokunulmadı

---

## 1. Kısa hüküm

Admin’i **tek SPA’ya çevirmeyin**. İki yüzey ayrı kalsın:

| Yüzey | Öneri | Neden |
|-------|--------|--------|
| **Admin shell** (CRUD, settings, listeler, menü, medya picker kabuğu) | **Razor MVC Area + Tailwind v4 + TypeScript ES modules (Vite)** | Usta birikimi güçlü; form/antiforgery/SSR uygun; Piranha/Awesome kabuk kalıbı |
| **Canvas designer** | **React 19 + TS + Vite island** (+ SignalR preview) | DnD/state yoğun; reference-analysis §10 |

Ortak: aynı design tokens (Tailwind/brand), aynı `api-client`/CSRF, Vite paketleme. **Blazor / Vue / Lit** shell için birincil değil; Lit uzun vadede widget editor extension opsiyonu.

---

## 2. Bugünkü Usta Yapı Admin stack

Kaynak: `internal/ustayapi-admin-frontend-stack.md`

| Katman | Gerçek |
|--------|--------|
| Sunucu | ASP.NET Core **MVC Razor Area** `Areas/Admin`; `_AdminLayout` (sidebar/header/main) |
| CSS | Tailwind **v4** — `site-admin.css` → `admin.css` (`@tailwindcss/cli` + MSBuild); Outfit; dark mode; brand navy/gold |
| JS | **Vanilla ES modules** (`type="module"`); Vite/Webpack **yok** |
| Core | `api-client.js`, `admin-core.js`, **özel** `admin-datatable.js` (jQuery DT değil; Bryntum/Telerik ruhu) |
| Sayfa script’leri | `wwwroot/js/admin/*-admin.js`, `media-picker.js`, form-builder |
| Canvas | `wwwroot/js/page-builder/*` (ayrı; Page Create/Edit Scripts) |
| Vendor | Font Awesome 7, SweetAlert2; TinyMCE/Quill yok (özel WYSIWYG) |
| npm | Yalnızca `tailwindcss` + `@tailwindcss/cli` |
| Yok | Blazor, React, Vue, Angular |

**Sonuç:** Kabuk zaten “Razor + progressive enhancement”; canvas ayrı JS adası. Zest kararı bunu bilinçli mimariye sabitlemeli.

---

## 3. Shell vs Canvas ayrımı (zorunlu)

```text
/admin/*                    ← SHELL (çoğu sayfa)
  sidebar, header, index tables, create/edit forms,
  settings tabs, media library page, menu tree, users…

/admin/pages/{id}/edit      ← CANVAS ISLAND (tek yoğun yüzey)
  #zest-canvas mount → React bundle
  + SignalR preview hub
  settings drawer / palette / DnD
```

| Endişe | Shell | Canvas |
|--------|-------|--------|
| Etkileşim yoğunluğu | Orta (form, tablo, modal) | Çok yüksek (DnD, undo, viewport) |
| SEO/SSR ihtiyacı | Auth SSR + antiforgery faydalı | SPA island yeterli |
| Yeniden yazım maliyeti | Düşük (mevcut Razor korunur) | Orta (JS → React göçü) |
| Referans CMS | Piranha Razor Manager; Awesome hydrate | WP Gutenberg; Umbraco Block Grid UI; Piranha Vue pageedit |

Shell’i React/Lit full SPA yapmak: tüm Index/Create form’ları, DataTable, ValidationSummary, CSRF ve ViewComponent’leri yeniden yazmak demektir — **ROI düşük**. Canvas’ı vanilla’da bırakmak: ölçek/DX riski — **ROI yüksek göç**.

---

## 4. Teknoloji karşılaştırması (Admin shell odaklı)

| Seçenek | Artı | Eksi | Shell için | Canvas için |
|---------|------|------|------------|-------------|
| **Razor + TS modules + Vite** | Mevcut kod; SSR; antiforgery; hızlı CRUD | Tip/build disiplini eklenmeli | **Birincil** | Köprü / değil uzun vade |
| **React full admin SPA** | Tek dil UI; component market | Tüm shell yeniden yazım; routing/auth çiftliği | Aşırı | Island olarak evet |
| **Vue 3 island / SPA** | Hafif; Piranha benzeri | Ekip/ecosystem; shell yeniden yazım (SPA ise) | Hayır (shell) | Alternatif A |
| **Lit / WC admin** | Umbraco yolu; eklenti registry | Shell yeniden yazım; DT/form ekosistemi ince | Hayır (şimdi) | Widget editor opsiyon |
| **Blazor Server/WASM** | C# tek dil | SignalR sticky; DnD zayıf; mevcut Razor/JS yatırımı çöpe | Hayır | Hayır (birincil) |
| **Alpine/htmx** | İnce enhancement | Canvas için yetersiz; datatable karmaşıklığı | Shell’de opsiyonel baharat | Hayır |

CMS referans özeti: başarılı .NET CMS’ler çoğu **Razor (veya ince host) + yoğun editör için ada SPA** (Piranha, Awesome, Umbraco backoffice ayrı paket). Full Angular admin (Squidex) headless ürün; Zest SSR+katalog admin’ine uymaz.

---

## 5. SSR / hydrate / paketleme

### 5.1 Shell

- **SSR:** Razor view’lar sunucu render (form alanları, menü ACL, antiforgery token meta).
- **Hydrate değil — progressive enhancement:** `admin-datatable`, picker’lar, SweetAlert, tablar ES module ile bağlanır.
- **Build:** Vite ile `wwwroot/js/**` → typed bundle(lar); CSS mevcut Tailwind pipeline (Vite plugin veya CLI kalsın).
- **Code-split:** `admin-core` + lazy `*-admin` entry’leri (layout’taki 15 script etiketini azalt).

### 5.2 Canvas island

- Razor sayfa iskeleti + `<div id="zest-canvas" data-page-id="…">`.
- React hydrate/mount yalnızca bu düğümde (Awesome `#postList` kalıbı).
- Ayrı chunk: `zest-canvas.js`; SignalR client ayrı veya aynı pakette.
- Preview: ayrı route/iframe + hub (Piranha).

### 5.3 Paylaşılan paketler

```text
packages/
  zest-admin-tokens/     # Tailwind theme / CSS variables
  zest-admin-core/       # api-client, csrf, swal helpers (TS)
  zest-datatable/        # mevcut AdminDataTable’ın TS portu
  zest-canvas/           # React designer
  zest-widget-sdk/       # manifest + editor host
```

NuGet host yalnızca static dist serve eder; CMS Feature paketleri editor asset gömebilir (reference-analysis §4.10 / §9.2).

---

## 6. Usta → Zest migration path (Admin)

Kod yazmadan faz planı:

| Faz | Shell | Canvas |
|-----|-------|--------|
| **0** | Olduğu gibi çalışır | Olduğu gibi çalışır |
| **1** | Vite + TypeScript; `api-client` / `admin-core` / `admin-datatable` port; davranış aynı | page-builder JS’i Vite paketle (henüz React yok) |
| **2** | Script etiketlerini entrypoint’e indir; media-picker UX güçlendir (kütüphane) | Typed store + testler |
| **3** | Razor form/partial’lar kalır; isteğe bağlı küçük React/Lit widget (karmaşık picker) | **React canvas island** mount; DnD |
| **4** | — | SignalR preview; edit≠publish toolbar |
| **5** | Global pane admin (DNN/Joomla) Razor+TS | Widget manifest + AllowedParents |

**Kırmızı çizgi:** Index/DataTable/Settings’i Faz 1–3’te React’e taşıma. Önce canvas ve paylaşılan core.

---

## 7. Net öneri + alternatifler

### 7.1 Öneri (varsayılan)

1. **Admin shell = Razor Area + Tailwind v4 + TypeScript ES modules (Vite)**  
2. **Canvas = React 19 island (Vite) + SignalR preview**  
3. **Paylaşılan tokens + api-client**  
4. **Blazor yok; Angular/Vue shell yok**  
5. **Lit** = ileride 3. parti property editor SDK (Umbraco ruhu), shell rewrite değil  

### 7.2 Alternatifler

| ID | Seçim | Ne zaman |
|----|--------|----------|
| **A** | Canvas’ta Vue 3 (React yerine) | Ekip Vue uzmanı; Piranha alışkanlığı |
| **B** | Lit-first backoffice (Umbraco tarzı) | Uzun vadede extension marketplace birincil ürün; büyük yeniden yazım bütçesi |
| **C** | Shell’e htmx/Alpine baharat | Minimal JS seven ekip; canvas yine React/Vue island |
| **D** | Full React Admin SPA | Yalnızca greenfield ve shell’i bilinçli feda — **önerilmez** (Usta yatırımı) |

### 7.3 Gerekçeler (kısa)

- Usta’da shell zaten olgun (DataTable, form pattern, layout); yeniden yazmak maliyet.
- Canvas tek başına en karmaşık UI; referans CMS’ler burada ada SPA kullanıyor.
- Tek Vite toolchain hem shell TS hem canvas React’i besler.
- Tailwind v4 + brand token’lar her iki yüzeyde ortak kalır (“TailAdmin” dili).
- reference-analysis ile uyumlu: §10 “Razor kabuk + React island”.

---

## 8. Çapraz linkler

- Ana CMS + canvas birleşik analiz: [`docs/zest-cms-reference-analysis.md`](./zest-cms-reference-analysis.md) (§8–§10)  
- Canvas stub: [`docs/zest-cms-frontend-canvas-analysis.md`](./zest-cms-frontend-canvas-analysis.md)  
- Usta stack kanıtı: [`internal/ustayapi-admin-frontend-stack.md`](../internal/ustayapi-admin-frontend-stack.md)  

Mutlak ana belge:  
`/cursor/stores/bc-352e866d-1591-4bc7-a1a4-013e95b8641d/docs/zest-cms-reference-analysis.md`
