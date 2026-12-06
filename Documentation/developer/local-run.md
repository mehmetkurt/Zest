# Yerel çalıştırma (Admin + Public)

## Portlar

| Host | Proje | Dev URL |
|------|--------|---------|
| **Admin** | `codeislife.Zest.Web.Admin` | `http://localhost:5289` |
| **Public** | `codeislife.Zest.Web.Public` | `http://localhost:5122` |

`launchSettings.json` HTTPS profilleri ayrıca 7070 (Admin) / 7030 (Public) dinleyebilir; günlük smoke için HTTP portları yeterlidir.

## Shared CMS connection string

İki process **ürün yüzeyi** ayrımıdır (yönetim vs site); ikisi de **aynı CMS store**’a bakmalıdır.

| Anahtar | Kural |
|---------|--------|
| `ConnectionStrings:Zest` | Admin **ve** Public **aynı** değer |
| `Zest:SharedCms` | Dual-host fingerprint (`IZestSharedCmsGuard`); drift ⇒ boot fail / ready 503 |
| `Zest:Persistence:Provider` | Admin **ve** Public **aynı** (`Sqlite` · `PostgreSql` · `MongoDb`) |
| Sqlite dosya | Host’lar `../../zest.shared.db` paylaşır (kod + appsettings + Installation boş CS varsayılanı aynı); göreli yol **ContentRoot**’a çözülür. Per-host `Data Source=zest.db` → Admin=`…/Web.Admin/zest.db` ≠ Public=`…/Web.Public/zest.db` → Shared-CS guard fail / Studio 404 |
| `ConnectionStrings:ZestIdentity` | Yalnız Admin; CMS’ten bağımsız olabilir |
| Blob / backup / DataDir | `../../zest-blobs`, `../../zest-backups`, `../../zest-data` paylaşılır |

```text
[Editör] → Admin :5289 ──┐
                         ├──► tek CMS store (Zest CS) ◄── Public :5122 ← [Ziyaretçi]
[Identity] → Admin-only
```

**Farklı CS:** Admin draft/publish bir store’a yazar; Public başka store okur → canlı site eski/boş; Save≠Publish yanılsaması kırılır. `Zest:SharedCms` (CPH-DB0) fingerprint drift’i boot fail veya `/health/ready` 503 ile yakalar.

**Local green checklist:** Admin + Public aynı `ConnectionStrings:Zest` + aynı `Zest:Persistence:Provider`; Development overlay’de de shared path; Installation wizard boş/legacy Sqlite CS → `../../zest.shared.db` (veya ContentRoot’tan mutlak repo-kök `zest.shared.db`). Prod deploy bu fix’in parçası değil.

### Legacy / mutlak per-host drift (Public=shared · Admin=`…/Web.Admin/zest.db`)

Semptom: Shared-CMS guard veya ready mesajında Public fingerprint `zest.shared.db`, Admin fingerprint `…/Web.Admin/zest.db` (veya tersi).

Boot (her iki host) artık şunları shared’e zorlar:

- bare / `./zest.db`
- ContentRoot-relative per-host Data Source
- mutlak `…/Web.Admin|Web.Public/zest.db` (Installation overlay veya env/secrets)
- overlay disk rewrite + memory path override

**Silinmeyen** `src/codeislife.Zest.Web.Admin/zest.db` dosyası boot’u kırmaz — path override yeter; dosyayı silmek zorunlu değil.

Local temiz başlangıç (önerilen):

1. **Pull** master (kalıcı coerce PR sonrası)
2. **Sil (önerilen):** `zest-data/appsettings.Installation.json`  
   (`Zest:Installation:DataDir` = `../../zest-data`)
3. **veya** aynı dosyada `ConnectionStrings:Zest` = `Data Source=../../zest.shared.db`
4. Opsiyonel: per-host artıkları sil — `…/Web.Admin/zest.db`, `…/Web.Public/zest.db` (kalırsa da OK)
5. Admin + Public’i **ikisini de** yeniden başlat
6. Doğrula: her iki host `/health/ready` yeşil; fingerprint’te yalnız `zest.shared.db` (Admin≠`…/zest.db`)

## Bootstrap (kısa)

Her host `Program.cs` içinde paket yığını + Control Plane:

- `AddZestPackageStack(env, config)` — dinamik paket keşfi (output + `plugins/`; sabit typeof listesi yok)  
- `AddZestPackageControlPlane` + `UseZestPackageControlPlane`  
- Health: `/health/live` · `/health/ready`  
- Teşhis: `GET /_zest/packages` (yüzeye göre)

Ayrıntı: [control-plane.md](control-plane.md).

## Build / test

```bash
dotnet build codeislife.Zest.slnx
dotnet test src/codeislife.Zest.Core.Tests/codeislife.Zest.Core.Tests.csproj
```

Page Studio / Public Edit odaklı filtre örneği:

```bash
dotnet test src/codeislife.Zest.Core.Tests --filter \
  "FullyQualifiedName~Studio|FullyQualifiedName~PageBuilder|FullyQualifiedName~PublicEditor|FullyQualifiedName~ZestSqliteConnectionString"
```

## Auth (dev)

Varsayılan `Zest:Auth:Mode=CookieStub`. Stub hesaplar: `editor` / `publisher` / `admin` / `media` (capability’ler README’de).  
`zest.edit` ≠ `zest.publish`.

## Public Studio köprüsü

Public sticky **Studio’yu aç** → Admin `GET /admin/pages/open-studio?slug=&pageId=&returnUrl=`.  
Slug fallback + shared Sqlite ContentRoot çözümlemesi #156 ile land edilmiştir.

Kullanıcı akışı: [../user/page-studio.md](../user/page-studio.md).
