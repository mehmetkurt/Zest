# Observability + metric release gate (CPH-O1 + ZD-OTel)

**CI takip prefs kapalı** — eşikler kod + doküman iskeleti; otomatik GitHub Actions gate bağlanmaz.  
OTel collector / prod exporter kurulumu OUT (Mehmet onayı).

## Live ≠ Ready

| Endpoint | Anlam | Trafik |
|----------|-------|--------|
| `/health/live` | Process ayakta | LB liveness; drain’de bile 200 olabilir |
| `/health/ready` | Trafik alabilir (DB ping, schema, shared-CS, drain) | Cutover / upstream only if 200; 503 sade gövde |

## Log scope

`UseZestReleaseLogScope` → her istekte:

- `zest.releaseId` (`Zest:Observability:ReleaseId`)
- `zest.slot` (`Zest:Observability:Slot`)

Blue-Green / K8s annotation ile slot/release ayırt edilir.

## Metric gate iskelet (kod)

| Tip | Rol |
|-----|-----|
| `ZestReleaseMetricGateOptions` | `Zest:Observability:MetricGate` eşikleri |
| `ZestReleaseMetricSample` | Collector/job’dan gelen ölçüm |
| `IZestReleaseMetricGate` / `ZestReleaseMetricGateEvaluator` | Eşik karşılaştırma |

Önerilen varsayılanlar (politika örneği, evrensel standart değil):

| Sinyal | Eşik | Aksiyon |
|--------|------|---------|
| Ready 5xx oranı (yeni slot) | &gt; 1% / ~2 dk | Cutover geri al |
| App 5xx vs baseline | &gt; ×2 | Duraklat + rollback hazır |
| P95 latency vs baseline | &gt; ×1.2 | Duraklat + incele |
| Örneklem | n=0 | Gate FAIL (erken başarı yok) |

```csharp
// Operatör / harici job örneği (CI takip yok)
var gate = sp.GetRequiredService<IZestReleaseMetricGate>();
var result = gate.Evaluate(sample);
if (!result.Passed) { /* upstream geri */ }
```

## OTel attribute haritası (iskelet)

| Attribute | Kaynak |
|-----------|--------|
| `service.version` / `zest.releaseId` | `Zest:Observability:ReleaseId` |
| `deployment.environment.slot` / `zest.slot` | `Zest:Observability:Slot` |
| http.server request metrics | Host / ASP.NET instrumentation (collector OUT) |

## Rollback runbook (özet)

1. Metric gate FAIL veya smoke kırığı → trafik genişletmesini durdur.  
2. Upstream’i önceki immutable `/releases/{eskiId}` slot’una al.  
3. Drain yeni (başarısız) slot; job sahipliğini geri al.  
4. HTTP + iş metrikleri + DB bütünlüğü doğrula.  
5. Contract uygulanmadıysa schema geriye uyumlu kalır.

Prod deploy / OTel collector OUT.
