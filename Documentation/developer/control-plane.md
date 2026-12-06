# Module + Widget Control Plane

**Durum:** CP0–CP9 **COMPLETE** + **CPH-DB0→X1 hardening landed**.  
**Sabit:** **CP0–CP9 kapalı ≠ tam ZD (zero-downtime) parity** — operatör cutover / prod deploy hâlâ OUT.

Kod: `src/codeislife.Zest.Core/ControlPlane/` · şablon: `deploy/`.

## Ne land edildi?

```text
Web.Admin / Web.Public
  └─ AddZestPackageStack(…)
        + IZestSharedCmsGuard (CPH-DB0)
        + readiness DB/schema/warm-up (CPH-R1)
        + ApplicationStopping drain (CPH-D1)
        + Migration tek migrator (CPH-M1)
        + requiredSchemaVersion enforce (CPH-S1)
        + AddZestDataProtection (CPH-K1)
        + UseZestReleaseLogScope (CPH-O1)
  /health/live · /health/ready (503 sade)
  GET /_zest/packages
deploy/nginx · deploy/systemd  (şablon; prod deploy yok)
```

| CPH | Rol |
|-----|-----|
| DB0 | Shared-CS/Provider fingerprint → boot fail / ready 503 |
| R1 | DB ping · schema pin · warm-up GET · sade 503 |
| D1 | Stopping → not-ready → Drain → grace → ShutdownTimeout |
| M1 | `Zest:Migration` — Public migrate off; MigratorHostId=Admin |
| S1 | Preflight `requiredSchemaVersion` ↔ ledger |
| P1 | nginx/systemd Blue-Green şablon + [cutover](blue-green-cutover.md) |
| K1 | Shared DP ApplicationName + KeyPath |
| O1 | `zest.releaseId` / `zest.slot` log · [gates](observability-gates.md) |
| X1 | Docs/README senkron |

Process Blue-Green **doktrin** birincil; **in-process hot-swap OUT**.

## CP0–9 ≠ tam ZD parity

| Landed | Hâlâ OUT / operatör |
|--------|---------------------|
| Ready/live, drain FSM, shared-CS enforce, warm-up GET | Canlı prod cutover (Mehmet onayı) |
| Schema enforce + tek migrator | Immutable `/releases/{id}` host layout zorunluluğu |
| deploy/ şablon | K8s probes, OTel collector, metric CI gate |

## OUT (bilinçli)

- Prod deploy / marketplace / hot-swap birincil  
- Theme müşteri Acceptance · Studio ürün dalgası  

Katkı: [../../CONTRIBUTING.md](../../CONTRIBUTING.md) · [../../README.md](../../README.md).
