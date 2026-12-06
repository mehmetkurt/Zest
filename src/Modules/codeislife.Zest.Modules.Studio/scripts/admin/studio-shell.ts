/**
 * Page Studio shell — progressive enhancement (hub + immersive canvas mount).
 * React island (@codeislife/zest-canvas) ayrı yüklenir; bu dosya mount sınıflarını
 * ve document işaretini senkron tutar. Close navigasyonu island Toolbar’dadır.
 */

function applyCanvasMountChrome(root: HTMLElement): void {
  const studio = root.getAttribute("data-studio") === "1";
  const immersive = root.getAttribute("data-immersive") === "1";
  root.classList.add("zest-canvas-mount");
  root.classList.toggle("zest-canvas-mount--studio", studio);
  root.classList.toggle("zest-canvas-mount--fallback", !studio);
  root.classList.toggle("zest-canvas-mount--immersive", immersive);
  document.documentElement.dataset.zestStudio = studio ? "1" : "0";
  if (immersive) {
    document.body.classList.add("zest-studio-immersive");
    document.body.dataset.zestStudioImmersive = "1";
  }
}

export function initStudioShell(doc: Document = document): void {
  const hub = doc.querySelector<HTMLElement>(".zest-studio");
  if (hub) {
    hub.dataset.zestStudioShell = "1";
  }

  const canvas = doc.getElementById("zest-canvas");
  if (canvas) {
    applyCanvasMountChrome(canvas);
  }
}

declare global {
  interface Window {
    initStudioShell?: typeof initStudioShell;
  }
}

window.initStudioShell = initStudioShell;

if (document.readyState === "loading") {
  document.addEventListener("DOMContentLoaded", () => initStudioShell(), { once: true });
} else {
  initStudioShell();
}
