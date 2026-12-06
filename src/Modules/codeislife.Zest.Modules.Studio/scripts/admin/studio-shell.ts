/**
 * Page Studio shell — progressive enhancement (hub + canvas mount chrome).
 * React island (@codeislife/zest-canvas) ayrı yüklenir; bu dosya mount sınıflarını
 * ve document işaretini senkron tutar.
 */

function applyCanvasMountChrome(root: HTMLElement): void {
  const studio = root.getAttribute("data-studio") === "1";
  root.classList.add("zest-canvas-mount");
  root.classList.toggle("zest-canvas-mount--studio", studio);
  root.classList.toggle("zest-canvas-mount--fallback", !studio);
  document.documentElement.dataset.zestStudio = studio ? "1" : "0";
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
