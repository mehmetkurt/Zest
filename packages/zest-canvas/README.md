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
  data-hub-url="/hubs/preview"
  data-studio="1"
  data-immersive="1"
  data-close-url="/admin/pages"></div>
<script type="module" src="~/assets/zest-canvas.js"></script>
```

`data-studio="1"` → Page Studio üç panel; `"0"` veya yok → ince fallback. Host: `Zest.Studio` (display: Page Studio) aktifliği.  
`data-immersive="1"` + `data-close-url` → in-context shell; toolbar **Close**.  
Legacy `Zest.PageBuilder` hub (`/admin/page-builder`) → Page Studio (B6); island sürümü değişmez.
Odoo = UX ilhamı (element / şema properties / DnD / üç panel); model/view/automation parity **yok**.

## v0.10.19 (Studio→Public structure + Publish UX)

- **Fix:** Close Public returnUrl → yayınlanmamışsa `?zest_draft=1` (Save ≠ Publish)
- **Yayınla…** önce draft flush; host form publish flush köprüsü (`__zestCanvasFlushDraft`)
- Domain/mapper/Public HTML satır stil round-trip host tarafında (bu paket Close/flush UX)

## v0.10.18 (Properties offcanvas selection fix)

- **Fix:** özellik rail/drawer içi tık seçimi temizlemiyor / paneli kapatmıyor (kök `zc-root` click-outside → board-only F3)
- `SettingsDrawer` stopPropagation; `clickTargetClearsSelection` sözleşme testi

## v0.10.17 (Sütun resize + NestedRows polish)

- **Sütun genişlik:** hücreler arası drag handle · oran presets `1/1` · `1/2` · `1/3·2/3` · `2/3·1/3` · `1/3` · `1/4…` · `+ Sütun` (max 4)
- **NestedRows polish:** iç düzen grid = kök satır; presets/resize; boş state CTA; boş hücre sil
- Store: `setRowCellSpans` · `applyColumnPreset` · `addCellToRow` · `removeCellFromRow`

## v0.10.16 (Dirty / clipboard / Area polish)

- **Dirty + Kaydet ≠ Yayınla:** toolbar **Kaydet** (flush) · **Yayınla…** (host şeridine odak) · `Kaydedilmedi` / `Yayınlanmamış` rozetleri · `beforeunload` · Ctrl/Cmd+S
- **Kopyala/yapıştır:** satır veya widget · Ctrl/Cmd+C/V/D · hücre/area kopyası yok · başarısızda OS clipboard’a izin
- **Area switcher:** header / main / footer / pane kısa etiket + banner + boş state (kabuk Area → Ana’ya dön)

## v0.10.15 (Stil chrome + medya UX + klavye)

- **Satır stil chrome:** arka plan · padding · hizalama · gap/visibility — properties + canvas görünümü (draft’a yazılır)
- **Medya UX:** image widget URL/alt polish; canvas’ta «Medyadan seç» + Admin `/admin/api/media` picker
- **Klavye:** Delete/Backspace seçimi sil · Esc clear · Ctrl/Cmd+Z undo · Shift+Z / Ctrl/Shift+Z redo (input/dialog çakışması yok)

## v0.10.14 (Inline edit + snippet derinliği)

- **Inline text edit:** heading/text/callout/hero — canvas’ta çift tık veya Enter → `contenteditable`
- **Yapı snippet’leri:** Callout / Media-Text / Text-Media / CTA / FAQ / Trust / Quote (mevcut widget’lar)
- **Tema ruhu önizleme:** Default public typography/spacing token’ları (`zc-public-*`); Theme.UstaYapi Acceptance OUT

## v0.10.13 (Website Edit derinliği)

- **Cihaz önizleme:** Masaüstü / Tablet (768) / Mobil (390) canvas çerçevesi
- **Anlamlı undo:** etiketli history (`Satır ekle`, `Widget düzenle`…) + Geçmiş menüsü + `undoTo`
- Public Edit/Studio şeridi host tarafında (Admin bridge → returnUrl Public)

## v0.10.12 (Website Edit WYSIWYG + yapı)

- **Canlı önizleme:** `WidgetLivePreview` — heading/text/image/callout/hero public tema ruhuna yakın
- **Yapı palette:** Title / Cover / 2–3 sütun (`structure-*` kalıplar, mevcut widget’lar)
- **Seçim chrome:** ↑↓ taşı · çoğalt · sil + dropzone `is-drop-target` göstergesi
- Satır grid: hücre `span` → `gridTemplateColumns` / `--zest-span`

## v0.10.11 (in-context immersive Close)

- Toolbar **Close** → `data-close-url` (dirty confirm)
- Mount: `data-immersive` · `resolveStudioCloseUrl` / `isImmersiveStudio`
- Preview bar CTA host tarafında (Studio’yu aç)

## v0.10.10 (Page Studio display)

- Toolbar / badge: **Page Studio** (Feature id `Zest.Studio` değişmedi)
- Ürün cümlesi hizası: CMS sayfa/layout stüdyosu; Odoo parity yok

## v0.10.9 (C6 cross-browser smoke)

- Playwright harness: Desktop Chromium / Firefox / WebKit + iPhone Safari emulation
- Vitest C6 baseline + focusTrap DOM; `BROWSER_SMOKE.md`
- `npm run test:smoke` (Admin host gerekmez)

## v0.10.8 (NestedRows temel UI)

- `NestedRowsBoard` — seçili/host widget altında iç satır ekle / widget ekle / sil
- Store: `addNestedRow` · deep `addWidget`/`updateWidget`/`removeWidget`/`removeRow`
- Breadcrumb nested path; SettingsDrawer deep find

## v0.10.7 (A6 List/repeater editor)

- `list` kind → `ListRepeaterControl` (ekle / sırala / sil / alan edit)
- `*Json` alanları string olarak kalır (faq/product-grid widget uyumu)
- Ham JSON fallback; faq + testimonial host Fields `list`

## v0.10.6 (A5 Relation/Related picker)

- `relation` — listeden seç (`GET /admin/api/studio/relations`); slug değeri
- `related` — path chip önerileri (`/relations/paths`); kolon üretmez
- product-grid host Fields: kategori relation + featuredProductPath related

## v0.10.5 (B5 Area bridge)

- Header/Footer/Pane → descriptor children from pane assignments
- `AreaBridgeBoard` + `/admin/panes` deep-link; content canvas ayrı

## v0.10.4 (B4 Area inspect)

- Tüm `StudioElementKind` inspectable — **Area** + row/cell/widget
- AreaSwitcher → `selection: { kind: "area" }` + structure fields

## v0.10.3 (B3 üç panel)

- **Studio rail** — Properties sabit üçüncü kolon (`variant="rail"`); fallback drawer
- `data-layout="three-panel"` · panel landmarks palette|canvas|properties

## v0.10.2 (B2 Area)

- **Area switcher** — header|content|footer|pane; palette + `canDrop(activeArea)`
- DropPolicy FE = Core empty-list semantics; content birincil canvas gövde

## v0.10.1 (B1 mount)

- **Mount** — `isStudioMode(data-studio)`; Feature yok/`0` → fallback kesin
- Smoke: Core `ZestStudioAvailability` + FE `studioMount` tests

## v0.10.0 (Studio)

- **Modes** — `modes/studio` + `modes/fallback`; path breadcrumb; row/cell/widget inspect
- **Controls registry** — kind → modül (`relation` / `related` / `list` dahil)
- **Host hydrate** — `GET /admin/api/settings/widgets` Fields + defaultConfig + placement
- **DnD** — Pointer + Touch + Keyboard; browserslist + Vite `build.target`
- **a11y** — focus trap, `prefers-reduced-motion`
- **Exports** — `./controls` · `./core/studioTypes` · `./registry` · `./modes` · `./a11y`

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

## v0.9.6 (Pattern inserter)

- **Kalıplar** — palet altında tıkla → draft sonuna satır ekle: `hero-tiles` · `catalog-cta` · `faq-quote`
- **Korunan:** autosave, revision, palette DnD, drawer, undo/redo, media picker, PreviewHub, testimonial coexist
- **Yok:** widget marketplace · kör recipe auto-apply

## v0.9.2 (Spec list)

- **Registry** — `spec-list` (`Widget.SpecList` — teknik özellik label/value; ürün detay canvas)
- **Korunan:** callout / hero / category-tiles / quote-form / trust-counters / project-gallery / product-grid / faq coexist, autosave, revision, palette, drawer, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace · cart

## v0.9.1 (Product grid)

- **Registry** — `product-grid` (`Widget.ProductGrid` — seçili katalog kartları; show-price; Teklif CTA; Tümü → `/urunler`)
- **Korunan:** callout / hero / category-tiles / quote-form / trust-counters / project-gallery / faq coexist, autosave, revision, palette, drawer, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace · cart · arama/filtre

## v0.9.0 (Trust + project gallery + FAQ)

- **Registry** — `trust-counters` + `project-gallery` + `faq` (sahte yıldız yok; sevkiyat/özel ölçü SSS)
- **Korunan:** callout / hero-slideshow / category-tiles / quote-form coexist, autosave, revision, palette, drawer, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace

## v0.8.0 (Hero + category tiles)

- **Registry** — `hero-slideshow` + `category-tiles` (`Widget.Hero` / `Widget.CategoryTiles` tip id eşleşmesi)
- **Korunan:** callout coexist, autosave, revision, palette, drawer, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace

## v0.7.0 (Widget package coexist)

- **Registry** — builtin `heading` / `text` / `image` + örnek `callout` (`codeislife.Zest.Widget.Callout` tip id eşleşmesi)
- **Public** — sunucu `IWidgetRenderingStrategy` ile aynı tip kimlikleri; canvas registry FE tarafında kalır
- **Korunan:** autosave, revision, palette, settings drawer, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace

## v0.6.0 (Autosave + revision UI)

- **Autosave** — debounce ile `PUT /admin/api/pages/{id}/draft` (Save ≠ Publish)
- **Hydrate** — `GET /admin/api/pages/{id}` draft satırları
- **Revision geçmişi** — list + “Taslağa yükle” (`POST …/revisions/{id}/restore`); Live/Publish yok
- **Korunan:** palette, settings drawer, registry, undo/redo, media picker, PreviewHub
- **Yok:** widget marketplace

## v0.5.0 (Palette + drawer)

- **Widget palette** — sol panel; registry’den builtin listesi
- **Settings drawer** — sağ ayar çekmecesi (seçimde açılır); media picker korunur
- **DnD polish** — paletten hücreye sürükle-bırak + mevcut widget sıralama/taşıma
- **Korunan:** registry, undo/redo, Admin media picker, PreviewHub
- **Yok:** widget marketplace

## v0.4.0 (Canvas v2)

- **Widget registry** — builtin `heading` / `text` / `image`; `widgets/zest.widget.schema.json`
- **Undo / redo** — geçmiş yığını + toolbar + Ctrl/Cmd+Z / Shift+Z (yazım birleştirmeli)
- **Media picker** — Inspector → Admin `/admin/api/media` (aynı kütüphane)

## Preview token

- `data-draft-token` — host’un ürettiği **imzalı kısa ömürlü** token (HMAC; `Zest:PreviewToken`); kararlı pageId hash yok
- Join/Push süresi dolmuş / geçersiz token’ı reddeder; FE token’ı opak taşır

## v0.3.0 (PreviewHub sync)

- SignalR `/hubs/preview` — `JoinPreviewAsync` / `PushDraftAsync` / `DraftUpdated`
- Editor draft push (debounce) → preview viewport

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
