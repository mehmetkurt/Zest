# Module + Widget Control Plane

**Durum:** CP0–CP9 **COMPLETE** (paket kontrol düzlemi).  
**Sabit:** **CP0–CP9 kapalı ≠ ZD (zero-downtime) parity.**

Kod: `src/codeislife.Zest.Core/ControlPlane/`.

## Ne land edildi?

```text
Web.Admin / Web.Public
  └─ AddZestPackageStack(…)
        Themes + Features + Widgets
        AddZestAssetCatalog()            → IZestAssetCatalog
        AddZestPackageControlPlane()     → Catalog · Registry · Drain · Release · Ready
  /health/live · /health/ready
  GET /_zest/packages
```

| Bileşen | Rol |
|---------|-----|
| Catalog | Feature / Widget / Theme keşfi |
| Registry | Aktiflik, widget enablement, `IsDraining` |
| Asset upstream | SWA / `assets[]` warm-up URL envanteri |
| Lifecycle | Install → Activate → **Drain** → Deactivate → Retire |
| Release | `ZestReleaseManifest` + `IZestReleasePreflight` |
| Readiness | `IZestReadinessProbe` → `/health/ready` |

Process Blue-Green **doktrin** olarak birincil; **in-process hot-swap OUT**.

## CP0–9 ≠ ZD parity (dürüst sınır)

Control Plane, ZD rehberindeki *Release Registry + Module Engine + readiness/drain kancası* dilini process-içi iskelette land etti. Operasyonel ZD henüz yok:

| Var (iskelet) | Yok (borç / OUT) |
|---------------|------------------|
| `/health/live`·`/ready`, Drain FSM, manifest/preflight | Reverse proxy Blue-Green cutover |
| Paket catalog/registry | Shared-CS drift’in ready’de enforce’u |
| Warm-up URL + HTTP GET (CPH-R1) | Metric gate / OTel |
| Process stop içinde Drain | Proxy-öncesi not-ready + grace (CPH-D1) |
| Admin ∥ Public iki process | Bunlar sürüm slotu değil; ürün yüzeyi |

Admin + Public **aynı CMS CS** politikası: config + **CPH-DB0** `IZestSharedCmsGuard` (DataDir fingerprint; drift ⇒ boot fail / ready 503). CP connection string owner değildir. Ayrıntı: [local-run.md](local-run.md).

**CPH-R1 readiness:** DB ping (`IZestCmsConnectivity`) · opsiyonel `RequiredSchemaVersion` ↔ `IMigrationLedger` · warm-up HTTP GET (`Zest:Readiness`) · `/health/ready` 503 gövdesi sade.

## Host bootstrap

```csharp
// Her iki host Program.cs (özet)
builder.Services.AddZestPackageStack(/* standard assemblies */);
// stack içinde: AddZestPackageControlPlane + asset catalog
app.UseZestPackageControlPlane();
// Map /health/live + /health/ready
```

Lifecycle stop (**CPH-D1**): `ApplicationStopping` → process not-ready → `BeginDrain` → grace (`Zest:Drain:GracePeriodMs`) → `StopAsync` Drain→Deactivate→Retire; `HostOptions.ShutdownTimeout` = `Zest:Drain:ShutdownTimeoutSeconds`.

## OUT (bilinçli)

- Prod deploy / marketplace / hot-swap birincil yol  
- Theme müşteri Acceptance kapısı olarak Control Plane’e bağlama  
- Odoo / Studio ürün parity iddiası  

Katkı akışı: [../../CONTRIBUTING.md](../../CONTRIBUTING.md) · ürün durumu: [../../README.md](../../README.md).
