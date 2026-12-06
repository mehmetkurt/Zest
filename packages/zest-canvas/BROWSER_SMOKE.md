# Zest canvas — C6 cross-browser smoke

**Baseline (plan §5 / §10.4):** son 2 major Chrome · Firefox · Safari (+ Edge) · **iOS ≥ 16**.

| Kanıt | Konum |
|-------|--------|
| browserslist | `package.json` |
| Vite `build.target` | `vite.config.ts` → `es2022` + `chrome109` / `firefox115` / `safari16` |
| DnD sensors | `src/dnd/sensors.ts` — Pointer + Touch + Keyboard |
| Drawer focus trap | `src/a11y/focusTrap.ts` |
| reduced-motion | `src/a11y/reducedMotion.ts` + CSS |

## Harness

| Komut | Ne yapar |
|-------|----------|
| `npm test` | Vitest unit + C6 baseline + focusTrap DOM |
| `npm run test:smoke` | Playwright: **chromium · firefox · webkit · ios-safari (iPhone 13)** |

Smoke app: `smoke/` (Vite `5188`) — sortable DnD + drawer trap; Admin host gerekmez.

## Agent / CI notu

- Bu ortamda **gerçek cihaz iOS Safari yok**. `ios-safari` projesi = Playwright **WebKit + iPhone 13** emulation (TouchSensor delay ile).
- Desktop **Safari** = Playwright **webkit** (macOS Safari değil; WebKit motoru).
- Koşu kaydı PR / plan checklist’te hangi projelerin yeşil olduğu yazılır.

## Son koşu (C6 land)

| Proje | Drawer | DnD | reduced-motion |
|-------|--------|-----|----------------|
| chromium (Desktop Chrome) | ✓ | ✓ | ✓ |
| firefox (Desktop Firefox) | ✓ | ✓ | ✓ |
| webkit (Desktop Safari proxy) | ✓ | ✓ | ✓ |
| ios-safari (iPhone 13 / WebKit) | ✓ | ✓ | ✓ |

**12/12 passed** — `npm run test:smoke` + vitest C6 baseline/focusTrap.
