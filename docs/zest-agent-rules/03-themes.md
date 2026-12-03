# Zest Agent Rules — 03 Themes

## Sözleşme

- `IZestTheme` + `zest.theme.json`  
- Zone/pane listesi (en az: `Header`, `Content`, `Footer`)  
- Asset girişleri (css/js) manifest’te

## İlkeler

1. **Canvas gövde birincil** — sayfa içeriği Row/Cell/Widget; tema bunu sarmalar.  
2. **Pane yan ürün** — global header/footer/nav DNN/Joomla ruhu; canvas yerine geçmez.  
3. **Temada iş mantığı yok** — yalnızca layout, zone, stil, nav location.  
4. **Child theme** — ürün teması ≠ müşteri skin; override asset/layout ile.  
5. Aktivasyon öncesi validator (Ghost GScan ruhu) — ileride; MVP’de stub.

## Public host

- Aktif temayı çözer; zone’lara Feature/widget çıktısı yerleştirir.  
- Admin shell temadan **bağımsız** (ayrı Tailwind/brand tokens paylaşılabilir).

## Yapma

- Theme içinde EF/repository  
- Theme’den Admin API çağrısı  
- Canvas modelini theme’e gömme
