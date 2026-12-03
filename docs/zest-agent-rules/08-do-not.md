# Zest Agent Rules — 08 Do Not

## Kırmızı çizgiler

1. **Dış uygulama `src/` bağlama** — taşıma, ProjectReference veya “geçici köprü” yok.  
2. **Otomatik deploy yok** — staging/prod pipeline tetikleme; Mehmet açık isteği şart.  
3. **Zest PR’ını merge etme** — Mehmet onayı olmadan.  
4. **Admin’i full React/Angular/Blazor SPA yapma.**  
5. **Canvas’ı Blazor birincil yapma.**  
6. **Kör auto-update / preflightsiz migrate.**  
7. **Yalnızca SQL’i backup sayma.**  
8. **Temaya / Razor view’a iş mantığı gömme.**  
9. **Content API ile Admin API’yi tek yüzeyde karıştırma.**  
10. **Draft’ı live gibi yayınlama** (Save ≠ Publish).  
11. **YesSql / zorunlu event sourcing / AngularJS / WebForms taban.**  
12. **Erken native multi-site / tek DB çok müşteri tuzağı.**  
13. **Platformus OODM / Lynicon Fair Source taban alma.**  
14. **Umbraco veya başka CMS’i drop-in Zest yapma.**  
15. **Agent rules / MVP belgesini okumadan Zest kodu yazma.**  
16. **README checklist’i atlama** — anlamlı değişiklikte “güncellenmesi gerekenler” maddelerini güncellemeden PR kapatma.

## Tercih çakışması

Başka ürün remediation tercihleri **Zest işlerine uygulanmaz**. Zest için: bu depo kökü, ayrı PR, merge/deploy kapalı ta ki Mehmet açsın.

## Şüphede

Dur; `00-overview` + `zest-mvp.md` + ilgili kural dosyasına dön. Dış kod tabanına “geçici köprü” önerme.
