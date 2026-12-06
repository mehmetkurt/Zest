# Immutable release layout (ZD-Rel / ZD §5 · §11)

**Şablon only — prod path’e yazma / cutover yok.**

```text
/opt/zest/
├── releases/
│   ├── 1.4.0/                 # immutable artefact (yazma yok)
│   │   ├── codeislife.Zest.Web.Public.dll
│   │   ├── codeislife.Zest.Web.Admin.dll   # veya ayrı host publish
│   │   ├── plugins/                         # opsiyonel paketler (startup keşif)
│   │   └── release.json                     # ZestReleaseManifest
│   └── 1.5.0/
│       ├── …
│       └── release.json
├── current-blue -> releases/1.4.0/          # slot symlink (opsiyonel)
├── current-green -> releases/1.5.0/
└── shared/
    ├── data-protection-keys/                # CPH-K1
    ├── zest-data/                           # DataDir / blobs
    └── zest-backups/
```

## Kurallar

1. Aktif dizine DLL kopyalama — her release ayrı `{id}` klasörü.  
2. `release.json` = `ZestReleaseManifest` (checksum + `requiredSchemaVersion` + opsiyonel `schemaPhase`).  
3. Slot (blue/green) **symlink veya systemd WorkingDirectory** ile `{id}`’ye işaret eder; içeriği mutate etme.  
4. Secret/env release paketinden ayrı (EnvironmentFile / secret store).  
5. Stage: [`../scripts/stage-release.sh.example`](../scripts/stage-release.sh.example).

Örnek manifest: [`1.5.0/release.json.example`](1.5.0/release.json.example) · Cutover: [`../../Documentation/developer/blue-green-cutover.md`](../../Documentation/developer/blue-green-cutover.md)
