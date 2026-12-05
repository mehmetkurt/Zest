/**
 * Admin contextual help — right off-canvas, pin, escape.
 * Markup: data-zest-help-* on layout partial.
 */

const STORAGE_PIN = "zest.admin.help.pinned";
const STORAGE_OPEN = "zest.admin.help.open";

export function initHelpPanel(): void {
  const panel = document.querySelector<HTMLElement>("[data-zest-help-panel]");
  const openBtn = document.querySelector<HTMLButtonElement>("[data-zest-help-open]");
  const closeBtn = document.querySelector<HTMLButtonElement>("[data-zest-help-close]");
  const pinBtn = document.querySelector<HTMLButtonElement>("[data-zest-help-pin]");
  const backdrop = document.querySelector<HTMLElement>("[data-zest-help-backdrop]");
  if (!panel || !openBtn) return;

  const body = document.body;
  let pinned = readBool(STORAGE_PIN);
  let open = pinned || readBool(STORAGE_OPEN);

  const sync = () => {
    panel.hidden = !open;
    panel.setAttribute("aria-hidden", open ? "false" : "true");
    openBtn.setAttribute("aria-expanded", open ? "true" : "false");
    body.classList.toggle("zest-help-is-open", open);
    body.classList.toggle("zest-help-is-pinned", open && pinned);

    if (backdrop) {
      const showBackdrop = open && !pinned;
      backdrop.hidden = !showBackdrop;
    }

    if (pinBtn) {
      pinBtn.setAttribute("aria-pressed", pinned ? "true" : "false");
      pinBtn.classList.toggle("is-active", pinned);
      pinBtn.textContent = pinned ? "Sabitlendi" : "Sabitle";
    }

    writeBool(STORAGE_PIN, pinned);
    writeBool(STORAGE_OPEN, open);
  };

  const setOpen = (next: boolean) => {
    open = next;
    if (!next) pinned = false;
    if (open) {
      document.dispatchEvent(new CustomEvent("zest:help-opened"));
    }
    sync();
  };

  openBtn.addEventListener("click", () => setOpen(!open));
  closeBtn?.addEventListener("click", () => setOpen(false));
  backdrop?.addEventListener("click", () => {
    if (!pinned) setOpen(false);
  });
  pinBtn?.addEventListener("click", () => {
    if (!open) {
      open = true;
      document.dispatchEvent(new CustomEvent("zest:help-opened"));
    }
    pinned = !pinned;
    sync();
  });

  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && open && !pinned) setOpen(false);
  });

  document.addEventListener("zest:nav-opened", () => {
    if (open && !pinned) setOpen(false);
    // Mobile: pinned help still yields to nav drawer (help pin ignored under 720px).
    if (open && window.matchMedia("(max-width: 720px)").matches) setOpen(false);
  });

  sync();
}

function readBool(key: string): boolean {
  try {
    return localStorage.getItem(key) === "1";
  } catch {
    return false;
  }
}

function writeBool(key: string, value: boolean): void {
  try {
    if (value) localStorage.setItem(key, "1");
    else localStorage.removeItem(key);
  } catch {
    /* private mode */
  }
}
