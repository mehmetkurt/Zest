# Zest Agent Rules — 00 Overview

**Zorunlu:** Her Zest işinde bu klasördeki kuralları oku.  
**Marka:** Zest · **code is life** · `codeislife.Zest`  
**Kök kod:** yalnızca bu depo (`mehmetkurt/Zest`)  
**MVP:** [`../zest-mvp.md`](../zest-mvp.md)

## Okuma sırası

1. `00-overview.md` (bu dosya)  
2. `01-architecture.md`  
3. İşe göre: `02-modules` · `03-themes` · `04-admin-frontend` · `05-canvas` · `06-update-backup`  
4. Her commit öncesi: `07-coding-standards.md` + `08-do-not.md`

## Kaynak karar belgeleri

- [`../zest-cms-reference-analysis.md`](../zest-cms-reference-analysis.md)  
- [`../zest-admin-frontend-tech.md`](../zest-admin-frontend-tech.md)  
- [`../zest-mvp.md`](../zest-mvp.md)

## Temel ilkeler (tek bakış)

| İlke | Özet |
|------|------|
| Bağımsız kök | Tüm Zest kodu bu depoda; dış uygulama `src/` bağlanmaz |
| İnce host | Admin + Public host; iş Feature paketlerinde |
| Canvas-first | Row/Cell/Widget birincil; pane/region yan |
| Shell ≠ Canvas | Razor+TW+Vite shell; React island canvas |
| Draft ≠ live | Save ≠ Publish; edit ≠ publish yetkisi |
| Content ≠ Admin API | Ayrı yüzeyler |
| Güvenli update | Preflight → Backup → Lock → Migrate → Verify |
| Onay kapısı | Merge ve prod deploy yalnızca Mehmet açık onayı |
| Dokümantasyon | Anlamlı değişiklikte README checklist + ilgili docs |

## PR / deploy

- Zest PR’ları **merge etme** (Mehmet onayı).  
- **Otomatik deploy yok.**  
- Preferences: prod deploy yalnızca Mehmet istediğinde.
