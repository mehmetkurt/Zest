/**
 * Page Studio shell — progressive enhancement (hub + immersive canvas mount).
 * React island (@codeislife/zest-canvas) ayrı yüklenir; bu dosya mount sınıflarını
 * ve document işaretini senkron tutar. Close navigasyonu island Toolbar’dadır.
 */
function applyCanvasMountChrome(root) {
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

function wirePublishFlush(doc = document) {
  // Kaydet ≠ Yayınla: host Yayınla, pending canvas autosave’i flush etmeden post etmesin.
  doc.querySelectorAll("form.zest-pages-publish").forEach((form) => {
    if (form.dataset.zestPublishFlushBound === "1") return;
    form.dataset.zestPublishFlushBound = "1";
    form.addEventListener("submit", (event) => {
      if (form.dataset.zestFlushed === "1") return;
      event.preventDefault();
      const flush = window.__zestCanvasFlushDraft;
      Promise.resolve(typeof flush === "function" ? flush() : undefined)
        .catch(() => {
          /* flush hata → yine de publish denensin; sunucu mevcut draft’ı kullanır */
        })
        .finally(() => {
          form.dataset.zestFlushed = "1";
          if (typeof form.requestSubmit === "function") {
            form.requestSubmit();
          } else {
            HTMLFormElement.prototype.submit.call(form);
          }
        });
    });
  });
}

export function initStudioShell(doc = document) {
  const hub = doc.querySelector(".zest-studio");
  if (hub) {
    hub.dataset.zestStudioShell = "1";
  }

  const canvas = doc.getElementById("zest-canvas");
  if (canvas) {
    applyCanvasMountChrome(canvas);
  }

  wirePublishFlush(doc);
}

window.initStudioShell = initStudioShell;

if (document.readyState === "loading") {
  document.addEventListener("DOMContentLoaded", () => initStudioShell(), { once: true });
} else {
  initStudioShell();
}
