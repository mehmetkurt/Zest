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

**Local green checklist:** Admin + Public aynı `ConnectionStrings:Zest` + aynı `Zest:Persistence:Provider`; Development overlay’de de shared path; Installation wizard boş/legacy Sqlite CS → `../../zest.shared.db`. Prod deploy bu fix’in parçası değil.

### Legacy overlay drift (#167 sonrası hâlâ ayrı `zest.db`)

Eski Installation wizard `Data Source=zest.db` yazdıysa paylaşılan overlay her iki host’ta ContentRoot’a çözülür → Admin=`…/Web.Admin/zest.db`, Public=`…/Web.Public/zest.db`.

Boot artık boş/legacy CS’yi shared’e coerce eder ve overlay’i yeniden yazar; yine de local’de temiz başlangıç için:

1. **Sil (önerilen):** repo kökündeki `zest-data/appsettings.Installation.json`  
   (`Zest:Installation:DataDir` = `../../zest-data` → ContentRoot’tan repo `zest-data/`)
2. **veya override:** aynı dosyada `ConnectionStrings:Zest` = `Data Source=../../zest.shared.db`
3. İsteğe bağlı: per-host artıkları sil — `src/codeislife.Zest.Web.Admin/zest.db`, `src/codeislife.Zest.Web.Public/zest.db`
4. Admin + Public’i yeniden başlat; `/health/ready` yeşil, fingerprint’te `zest.shared.db` görünsün.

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
