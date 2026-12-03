# Zest Agent Rules — 07 Coding Standards

## Genel

- Dil: C# (`net11.0`, nullable, implicit usings) + TS/React (canvas)  
- Namespace kökü: `codeislife.Zest.*`  
- Company/Product metadata: `code is life` / `Zest` (`Directory.Build.props`)  
- TR kullanıcı metinleri; kod/identifier İngilizce

## C#

- Public API XML doc (sözleşmeler için)  
- Async: `*Async` + `CancellationToken`  
- DI: constructor injection; service locator kaçın  
- Feature kaydı host’ta explicit veya güvenli scan  
- EF yalnızca Infrastructure (+ Feature’ın kendi infra dilimi)

## Frontend

- Shell: TypeScript ES modules; `any` bilerek ve dar  
- Canvas: React function components; ada sınırını koru  
- Ortak tokens paketi; kopyala-yapıştır CSS değişkeni çoğaltma  
- Build: Vite; commit’te üretilmiş dist politikası Feature dokümanında

## Solution hijyeni

- Yeni proje `codeislife.Zest.slnx` içine eklenir  
- Dış solution’a Zest projesi bağlama  
- `Directory.Build.props` TFM/nullable tek kaynak

## Dokümantasyon (zorunlu)

Anlamlı her geliştirmede README’deki **Her geliştirmede güncellenmesi gerekenler** checklist’ini gözden geçir ve dokunulan maddeleri aynı PR’da güncelle (durum tablosu, MVP IN/OUT, agent-rules, manifest, TFM, canvas sürüm notu, breaking API).

## Test / build

- Her PR: `dotnet build codeislife.Zest.slnx` yeşil  
- Anlamlı davranış için unit test (sözleşme registry, manifest parse) tercih

## Commit

- Mesaj: `feat(zest): …` / `fix(zest): …` / `docs(zest): …`  
- Diff yalnızca bu depo (`mehmetkurt/Zest`); dış uygulama `src/` yok
