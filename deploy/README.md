# Zest deploy şablonları (CPH-P1 + ZD remaining)

**Şablon only — prod deploy / cluster apply / canlı cutover yok.** Agent otomasyonu bu klasörle trafik geçirmez; Mehmet açık onayı şart.

| Klasör | İçerik |
|--------|--------|
| `nginx/` | Blue/Green upstream + `/health/ready` gate örneği |
| `systemd/` | İki slot unit — WorkingDirectory = `/opt/zest/releases/{id}` |
| `k8s/` | RollingUpdate + live/ready/startup probes (ZD-K8s) |
| `releases/` | Immutable `/releases/{id}` layout + `release.json` örnek (ZD-Rel) |
| `scripts/` | `stage-release.sh.example` — immutable stage |

Operatör cutover: [`Documentation/developer/blue-green-cutover.md`](../Documentation/developer/blue-green-cutover.md)  
Metric gate: [`Documentation/developer/observability-gates.md`](../Documentation/developer/observability-gates.md)  
EMC: release `schemaPhase` + `IZestExpandMigrateContractChecklist`
