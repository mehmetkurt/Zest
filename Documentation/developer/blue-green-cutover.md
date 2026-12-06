# Blue-Green cutover runbook (şablon)

**Durum:** CPH-P1 + ZD-Rel artefakt — **prod deploy yok.**  
Şablonlar: [`../../deploy/`](../../deploy/).

## Immutable release layout

```text
/opt/zest/releases/{releaseId}/     # yazılmaz; stage-release ile oluşturulur
/opt/zest/shared/                   # DP keys + DataDir + backups
systemd WorkingDirectory → releases/{id}
```

Ayrıntı: [`../../deploy/releases/`](../../deploy/releases/) · stage: [`../../deploy/scripts/stage-release.sh.example`](../../deploy/scripts/stage-release.sh.example)

## Önkoşul

1. Shared CMS CS + Provider (CPH-DB0)  
2. Shared DataDir + Data Protection keys (CPH-K1)  
3. Schema **Expand** tamam; `requiredSchemaVersion` ledger’da (CPH-S1)  
4. Release `schemaPhase` EMC checklist’ten geçti (ZD-EMC) — **Contract** bu adımda yok  
5. Idle slot: `WorkingDirectory=/opt/zest/releases/{yeniId}`; `/health/ready` 200  
6. `release.json` checksum + pin’ler `IZestReleasePreflight` OK  

## Cutover sırası (ZD §4.3 / §5)

```text
1. stage-release → immutable /releases/{id}
2. Idle systemd unit’i yeni {id} ile başlat → ready=200 + warm-up + smoke
3. Nginx/LB upstream’i idle’a çevir (active ← idle) — nginx -t && reload
4. Gözlem penceresi (metric gate iskelet — Documentation/developer/observability-gates.md)
5. Eski slot: SIGTERM → ApplicationStopping not-ready (CPH-D1) → drain grace → stop
6. Eski release dizini silinmez (rollback penceresi); Contract ayrı PR/onay
```

## Proxy notları

- Cookie/map ile slot seçimi örnek (`deploy/nginx`); production’da tek aktif upstream tercihi.  
- Reload sonrası eski worker bağlantıları bitebilir — hemen `systemctl stop` etme.  
- K8s Rolling alternatifi: [`../../deploy/k8s/`](../../deploy/k8s/) (şablon; apply yok).

## Rollback

- Upstream’i önceki `{id}` slot’una al; process hâlâ `/releases/{eskiId}` altında.  
- Contract migration henüz yoksa DB geriye uyumlu.  
- Metric gate FAIL ⇒ aynı rollback.  
- Prod adımları yalnız Mehmet onayıyla.

## OUT

Marketplace · otomatik agent deploy · Theme.UstaYapi Acceptance · Studio ürün dalgası · hot-swap.
