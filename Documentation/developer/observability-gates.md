# Observability + metric gate (CPH-O1)

**CI takip prefs kapalı** — eşikler doküman; otomatik pipeline gate yok.

## Live ≠ Ready

| Endpoint | Anlam | Trafik |
|----------|-------|--------|
| `/health/live` | Process ayakta | LB liveness; drain’de bile 200 olabilir |
| `/health/ready` | Trafik alabilir (DB ping, schema, shared-CS, drain) | Cutover / upstream only if 200; 503 sade gövde |

## Log scope

`UseZestReleaseLogScope` → her istekte:

- `zest.releaseId` (`Zest:Observability:ReleaseId`)
- `zest.slot` (`Zest:Observability:Slot`)

Blue-Green cutover’da slot/release log’da ayırt edilir.

## Önerilen metric gate (manuel / operatör)

| Sinyal | Eşik önerisi | Aksiyon |
|--------|--------------|---------|
| Ready 5xx oranı (yeni slot) | &gt; 1% / 2 dk | Cutover geri al |
| 5xx uygulama | &gt; baseline ×2 | Gözlem + rollback hazır |
| Drain süresi | &gt; `ShutdownTimeout` | Timeout artır / uzun istek incele |
| Shared-CS drift log | herhangi | Boot/ready fail — CS düzelt |

Prod deploy / OTel collector OUT (Mehmet onayı yoksa).
