# Zest Agent Rules — 06 Update / Backup / Migration

## Boru hattı (zorunlu disiplin)

```text
[Release] NuGet codeislife.Zest.* + Host
  → [Preflight] RequiresZest / deps / widget-tema validator
  → [Backup] DB + blob + content export
  → [Lock] distributed AutoUpdate lock
  → [Migrate] versioned Up (ledger)
  → [Verify] integrity / smoke
  → success: release lock
  → failure: Down veya restore + quarantine
```

## Ayrım

| Kavram | Not |
|--------|-----|
| Kod/paket güncellemesi | ≠ şema migration |
| Version ledger | DB’de uygulanmış migration kayıtları |
| Backup | Yalnızca SQL yetmez — blob + içerik export |
| Rollback | Dosya geri sar · migration Down · yedekten restore |

## MVP iskelet

- `IMigrationLedger`, `IUpdatePreflight`, `IBackupService` arayüzleri  
- Implementasyon no-op veya in-memory kabul  
- Admin’den **kör self-update yok**

## Operasyon kuralları

1. Migration’ı “fark ettim, çalıştırdım” ile sessizce prod’a basma.  
2. Preflight geçmeden Migrate yok.  
3. Backup tamamlanmadan Lock/Migrate yok.  
4. Başarısızlıktan sonra quarantine; yarım state bırakma.  
5. Prod deploy / migrate **yalnızca Mehmet açık onayı**.

## Alınmayacaklar

- Kör auto-update  
- Yalnızca SQL dump’ı “backup” saymak  
- Ledger’siz `EnsureCreated` / sessiz schema drift
