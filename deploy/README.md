# Zest deploy şablonları (CPH-P1)

**Şablon only — prod deploy yok.** Agent / otomasyon bu klasörle canlı cutover yapmaz; Mehmet açık onayı şart.

| Klasör | İçerik |
|--------|--------|
| `nginx/` | Blue/Green upstream + `/health/ready` gate örneği |
| `systemd/` | İki slot unit (`zest-blue` / `zest-green`) |

Operatör cutover: [`Documentation/developer/blue-green-cutover.md`](../Documentation/developer/blue-green-cutover.md)
