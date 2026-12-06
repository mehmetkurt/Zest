# Kubernetes şablonları (ZD-K8s / ZD §9)

**Şablon only — `kubectl apply` / cluster deploy yok.** Prod cutover Mehmet açık onayı ister.

| Dosya | İçerik |
|-------|--------|
| `deployment.yaml` | RollingUpdate `maxUnavailable: 0` · startup/readiness/liveness probes · preStop örnek |
| `service.yaml` | ClusterIP → `http` port |

## Probe hizası

| Probe | Path | Anlam |
|-------|------|--------|
| startup / liveness | `/health/live` | Process ayakta (drain’de 200 olabilir) |
| readiness | `/health/ready` | Trafik alabilir (DB/schema/shared-CS/drain) |

## Notlar

- Image digest tercih et; örnek tag öğreticidir.
- `terminationGracePeriodSeconds` ≥ app `ShutdownTimeout` + preStop.
- Admin yüzeyi ayrı Deployment ile aynı shared CMS CS/DataDir politikasına uyar (CPH-DB0/K1).
- Canary/weighted traffic için ayrı ingress/gateway gerekir (bu şablon Rolling).

Blue-Green (VM): [`../nginx/`](../nginx/) · [`../../Documentation/developer/blue-green-cutover.md`](../../Documentation/developer/blue-green-cutover.md)
