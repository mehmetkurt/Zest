# Module + Widget Control Plane

**Durum:** CP0–CP9 **COMPLETE** + **CPH-DB0→X1** + **ZD remaining parity** (K8s/EMC/metric/releases iskelet).  
**Sabit:** **CP0–CP9 + CPH ≠ canlı prod cutover.** Operatör onayı olmadan deploy yok.

Kod: `src/codeislife.Zest.Core/ControlPlane/` · şablon: `deploy/`.

## Ne land edildi?

```text
Web.Admin / Web.Public
  └─ AddZestPackageStack(env, config)
        ZestPackageAssemblyDiscovery  → Modules.*/Widget.*/Theme.*.dll + plugins/
        + IZestSharedCmsGuard (CPH-DB0)
        + readiness DB/schema/warm-up (CPH-R1)
        + ApplicationStopping drain (CPH-D1)
        + Migration tek migrator (CPH-M1)
        + requiredSchemaVersion enforce (CPH-S1)
        + schemaPhase EMC checklist (ZD-EMC)
        + AddZestDataProtection (CPH-K1)
        + UseZestReleaseLogScope + IZestReleaseMetricGate (CPH-O1 / ZD-OTel)
  /health/live · /health/ready (503 sade)
  GET /_zest/packages
deploy/nginx · systemd · k8s · releases/{id}  (şablon; prod deploy yok)
```

**Paket keşfi:** process start + klasör taraması (ZD); in-process hot-swap OUT. Yeni paket = `src/Modules|Widgets|Themes/…` + slnx (+ isteğe bağlı `plugins/` drop-in); Shared typeof listesi yok.

| Faz | Rol |
|-----|-----|
| CPH-DB0…X1 | shared-CS · ready · drain · migrator · schema · nginx/systemd · DP · log |
| ZD-K8s | `deploy/k8s` probes + RollingUpdate |
| ZD-OTel | Metric gate evaluator + runbook (CI takip yok) |
| ZD-EMC | `schemaPhase` + `IZestExpandMigrateContractChecklist` → release preflight |
| ZD-Rel | Immutable `/releases/{id}` + cutover derinliği |

Process Blue-Green **doktrin** birincil; **in-process hot-swap OUT**.

## CP0–9 + CPH ≠ canlı cutover

| Landed (iskelet) | Hâlâ OUT |
|------------------|----------|
| Ready/live, drain, shared-CS, warm-up GET, EMC, metric gate kodu | Canlı prod cutover (Mehmet onayı) |
| `deploy/k8s|nginx|systemd|releases` şablon | Cluster apply / OTel collector prod |
| Immutable layout dokümanı | Host’ta gerçek stage (operatör) |

## OUT (bilinçli)

- Prod deploy / marketplace / hot-swap birincil  
- Theme müşteri Acceptance · Studio ürün dalgası  

Katkı: [../../CONTRIBUTING.md](../../CONTRIBUTING.md) · [../../README.md](../../README.md).
