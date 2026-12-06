# Blue-Green cutover runbook (şablon)

**Durum:** CPH-P1 artefakt — **prod deploy yok.**  
Şablonlar: [`../../deploy/`](../../deploy/).

## Önkoşul

1. Shared CMS CS + Provider (CPH-DB0)  
2. Shared DataDir + Data Protection keys (CPH-K1)  
3. Schema Expand tamam; `requiredSchemaVersion` ledger’da (CPH-S1)  
4. Idle slot yeni release ile boot; `/health/ready` 200  

## Cutover sırası (ZD §4.3 / §5)

```text
1. Idle slot’u başlat → ready=200 + warm-up
2. Nginx/LB upstream’i idle’a çevir (active ← idle)
3. Eski slot: SIGTERM / stop → ApplicationStopping not-ready (CPH-D1) → drain grace
4. Eski slot down; yeni = active
5. Gözlem penceresi; rollback = upstream geri + eski process ready
```

## Rollback

- Upstream’i önceki slot’a al.  
- Contract migration henüz uygulanmadıysa DB geriye uyumlu kalır.  
- Prod adımları yalnız Mehmet onayıyla.

## OUT

Marketplace · otomatik agent deploy · Theme.UstaYapi Acceptance · Studio ürün dalgası.
