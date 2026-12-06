# Zest Documentation

Public-safe rehberler — **son kullanıcı** ve **geliştirici**.  
Derin agent rules / plan / audit notları Context store’da kalır (`docs/` gitignore). Bu klasör Context’teki önemli özetlerin repoda tutulan kopyasıdır.

## İndeks

| Kim | Belge | Konu |
|-----|--------|------|
| Herkes | [README.md](../README.md) | Ürün özeti, durum tablosu, derleme |
| Geliştirici | [CONTRIBUTING.md](../CONTRIBUTING.md) | Branch/PR, local green, kırmızı çizgiler |
| Son kullanıcı | [user/page-studio.md](user/page-studio.md) | Studio açma · Sitede Edit · Kaydet ≠ Yayınla |
| Son kullanıcı | [user/README.md](user/README.md) | Kullanıcı rehberi indeksi |
| Geliştirici | [developer/local-run.md](developer/local-run.md) | Admin:5289 · Public:5122 · shared DB |
| Geliştirici | [developer/control-plane.md](developer/control-plane.md) | CP0–CP9 + CPH + ZD remaining · ≠ canlı cutover |
| Geliştirici | [developer/blue-green-cutover.md](developer/blue-green-cutover.md) | Immutable releases + proxy cutover |
| Geliştirici | [developer/observability-gates.md](developer/observability-gates.md) | Metric gate iskelet / runbook |
| Geliştirici | [../deploy/](../deploy/) | nginx · systemd · k8s · releases şablon |
| Geliştirici | [developer/README.md](developer/README.md) | Developer rehberi indeksi |

## Ne burada / ne Context’te?

| Burada (git) | Context (`docs/` gitignore) |
|--------------|------------------------------|
| Kurulum/çalıştırma özeti | Agent rules (`zest-agent-rules/`) |
| Page Studio kullanıcı akışı | Tam Studio feature / gap / test board |
| Control Plane + deploy şablon özeti | ZD audit matrisi, CPH + remaining parity planı |
| Shared-CS politikası | Operatör runbook’un tam hali |

## Çapraz bağlantılar

```text
README.md ──► Documentation/ ──► user/ + developer/
     │                ▲
     └─► CONTRIBUTING.md ───────┘
```

Anlamlı PR’larda README checklist + dokunulan bu dosyalar aynı değişiklik setinde güncellenir.
