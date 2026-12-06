# Page Studio — son kullanıcı

**Page Studio** (Sayfa stüdyosu) Zest’in CMS sayfa / layout düzenleyicisidir. Feature id `Zest.Studio`; menüde **Sayfa stüdyosu**. Odoo yalnızca UX ilhamıdır — model/view parity yoktur.

## Studio’yu açma

| Nereden | Ne olur |
|---------|---------|
| Admin **Sayfalar** listesi | **Studio’yu aç** / düzenle → `/admin/pages/{id}/edit` (Feature açıksa immersive tam ekran) |
| Admin önizleme | Üst barda **Studio’yu aç** |
| Hub `/admin/studio` | Durum + CTA; asıl çalışma alanı sayfa edit’tir |
| Public site (yetkili editör) | Sticky şerit → **Studio’yu aç** → Admin `open-studio` (slug + opsiyonel pageId) |

Feature kapalıysa normal Admin shell + klasik düzenle yolu bozulmaz.

**Close:** araç çubuğundaki Close → sayfa listesi veya güvenli Public `returnUrl`. Kirli draft varsa onay istenir.

## Sitede Edit

1. Admin sayfa listesinden **Sitede Edit** (`open-public`) — Public’te editör çerezi açılır.  
2. Public storefront’ta sticky **Düzenle** / **Studio’yu aç** şeridi görünür (anonim ziyaretçi görmez).  
3. **Studio’yu aç** Admin’e köprüler: `/admin/pages/open-studio?slug=…&pageId=…&returnUrl=…`  
   - GUID Admin DB’de yoksa **slug** ile sayfa bulunur (paylaşılan DB şart; aksi halde 404).  
4. İsteğe bağlı taslak önizleme: Public’te `?zest_draft=1` (veya henüz yayında değilken editör).

## Kaydet ≠ Yayınla

| Eylem | Etki | Yetki |
|-------|------|--------|
| **Kaydet** | Draft’ı yazar; canlı site değişmez | `zest.edit` |
| **Yayınla** | Draft → live (**zorunlu** canlı için) | `zest.publish` |

- Kirli durum (dirty) + tarayıcı kapanış uyarısı (beforeunload) vardır.  
- Yayınlamadan kaydetmek ziyaretçiye görünmez — Public’te **Taslağı göster** veya `?zest_draft=1` (editör çerezi).  
- **Yayınla…** (canvas) önce taslağı flush eder, sonra host şeridindeki **Yayınla**’ya odaklanır.  
- Close → Public returnUrl ve yayınlanmamış draft varsa `?zest_draft=1` önerilir.  
- Satır stil (bg/padding/gap/align) kaydedilir ve Public HTML’de render edilir.  
- Geri alma / Geçmiş canvas araç çubuğundadır; yayın geçmişi revision API ile ayrıdır.

## Website Edit (kısa)

Immersive canvas’ta: satır/hücre/widget seçimi · sürükle-bırak · sütun oranı · NestedRows · stil · medya · klavye · panoya kopyala · Area (header/main/footer) · cihaz çerçevesi · canlı önizleme.

Ayrıntılı geliştirici notu: [../developer/README.md](../developer/README.md) · ürün özeti: [../../README.md](../../README.md).
