# Zest’e katkı

**code is life** · ürün **Zest** · kök `codeislife.Zest` · public repo `mehmetkurt/Zest`.

Bu dosya geliştirici giriş kapısıdır. Son kullanıcı rehberi: [`Documentation/user/`](Documentation/user/). Derin mimari notlar Context’te kalır; repo’daki public-safe özetler [`Documentation/`](Documentation/) altındadır.

## Hızlı doğrulama

```bash
dotnet build codeislife.Zest.slnx
dotnet test src/codeislife.Zest.Core.Tests/codeislife.Zest.Core.Tests.csproj
```

İsteğe bağlı frontend:

```bash
cd packages/zest-canvas && npm install && npm test && npm run build
cd src/codeislife.Zest.Web.Admin/ClientApp && npm install && npm run build
```

## Branch / PR

| Kural | Değer |
|-------|--------|
| Branch öneki | `feature/` · `bug/` · `chore/` (veya eşdeğer) — **`cursor/` kullanma** |
| Commit | `feat(zest): …` / `fix(zest): …` / `docs(zest): …` / `chore(zest): …` |
| Diff | Yalnız bu depo; dış uygulama `src/` bağlanmaz |
| Doğrulama | **Local green** (`build` + `test`); GitHub Actions CI takip edilmez |
| Merge | Local yeşil PR’lar merge edilir; merge sonrası local + remote branch silinir |
| Prod deploy | Yalnız ürün sahibinin açık onayı; agent otomatik deploy yapmaz |

## Dokümantasyon zorunluluğu

Anlamlı her değişiklikten sonra:

1. [`README.md`](README.md) durum tablosu / ilgili satırlar  
2. README **Her geliştirmede güncellenmesi gerekenler** checklist’i  
3. Dokunulan public rehberler [`Documentation/`](Documentation/)  

`docs/` klasörü **gitignore**’dadır (Context store). Public içerik buraya **yazılmaz**; `Documentation/` veya kök `CONTRIBUTING.md` / `README.md` kullanın.

## Yerel host’lar

| Host | HTTP (dev) | Not |
|------|------------|-----|
| Admin | `http://localhost:5289` | `/admin` · canvas · Studio |
| Public | `http://localhost:5122` | canlı site · Edit/Studio şeridi |

**Shared CMS DB:** her iki host aynı `ConnectionStrings:Zest` + aynı `Zest:Persistence:Provider`. Ayrıntı: [`Documentation/developer/local-run.md`](Documentation/developer/local-run.md).

## Control Plane

Host bootstrap: `AddZestPackageStack(env, config)` (dinamik keşif) + Control Plane.  
Yeni paket: `src/Modules|Widgets|Themes/…` scaffold + slnx; host csproj glob — Program/Shared typeof listesi yok.  
**CP0–CP9 kapalı ≠ zero-downtime (ZD) parity.** Özet: [`Documentation/developer/control-plane.md`](Documentation/developer/control-plane.md).

## Page Studio (geliştirici kısa)

- Feature id `Zest.Studio` · display **Page Studio**  
- Public → Admin: `/admin/pages/open-studio?slug=&pageId=&returnUrl=`  
- **Kaydet ≠ Yayınla** (`zest.edit` ≠ `zest.publish`)  
- Kullanıcı akışı: [`Documentation/user/page-studio.md`](Documentation/user/page-studio.md)

## Kırmızı çizgiler (özet)

- Admin’i full SPA/Blazor yapma · Canvas’ı Blazor birincil yapma  
- Content API ile Admin API’yi birleştirme · Draft’ı live sayma  
- Kör auto-update / preflightsiz migrate · Otomatik prod deploy  
- Platform dokümanında müşteri markası hedef gösterme  

Tam indeks: [`Documentation/README.md`](Documentation/README.md).
