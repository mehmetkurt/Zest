/**
 * Admin mobile sidebar — left overlay drawer, escape, backdrop, focus trap, iOS scroll lock.
 * Markup: data-zest-nav-* on _AdminSidebar / _AdminHeader. Mutual exclusion with help.
 */

const MQ = "(max-width: 960px)";
const FOCUSABLE =
  'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

export function initMobileNav(): void {
  const sidebar = document.querySelector<HTMLElement>("[data-zest-nav-panel]");
  const openBtn = document.querySelector<HTMLButtonElement>("[data-zest-nav-open]");
  const closeBtn = document.querySelector<HTMLButtonElement>("[data-zest-nav-close]");
  const backdrop = document.querySelector<HTMLElement>("[data-zest-nav-backdrop]");
  const main = document.querySelector<HTMLElement>(".zest-main");
  if (!sidebar || !openBtn) return;

  const body = document.body;
  const media = window.matchMedia(MQ);
  let open = false;
  let scrollY = 0;
  let lastFocus: HTMLElement | null = null;

  const getFocusable = (): HTMLElement[] =>
    Array.from(sidebar.querySelectorAll<HTMLElement>(FOCUSABLE)).filter((el) => {
      if (el.hasAttribute("hidden") || el.getAttribute("aria-hidden") === "true") return false;
      if (el.closest("[inert]")) return false;
      const style = window.getComputedStyle(el);
      return style.display !== "none" && style.visibility !== "hidden";
    });

  const lockBodyScroll = () => {
    scrollY = window.scrollY;
    body.style.position = "fixed";
    body.style.top = `-${scrollY}px`;
    body.style.left = "0";
    body.style.right = "0";
    body.style.width = "100%";
    body.classList.add("zest-nav-scroll-lock");
  };

  const unlockBodyScroll = () => {
    body.classList.remove("zest-nav-scroll-lock");
    body.style.position = "";
    body.style.top = "";
    body.style.left = "";
    body.style.right = "";
    body.style.width = "";
    window.scrollTo(0, scrollY);
  };

  const sync = () => {
    const mobile = media.matches;
    if (!mobile) open = false;

    const drawerOpen = open && mobile;
    const wasLocked = body.classList.contains("zest-nav-scroll-lock");

    body.classList.toggle("zest-nav-is-open", drawerOpen);
    openBtn.setAttribute("aria-expanded", drawerOpen ? "true" : "false");
    sidebar.setAttribute("aria-hidden", mobile && !open ? "true" : "false");

    if (backdrop) {
      backdrop.hidden = !drawerOpen;
    }

    if (closeBtn) {
      closeBtn.hidden = !mobile;
    }

    if (main) {
      if (drawerOpen) main.setAttribute("inert", "");
      else main.removeAttribute("inert");
    }

    if (drawerOpen && !wasLocked) {
      lockBodyScroll();
    } else if (!drawerOpen && wasLocked) {
      unlockBodyScroll();
    }
  };

  const setOpen = (next: boolean) => {
    const mobile = media.matches;
    const willOpen = next && mobile;

    if (willOpen && !open) {
      lastFocus = document.activeElement instanceof HTMLElement ? document.activeElement : openBtn;
      document.dispatchEvent(new CustomEvent("zest:nav-opened"));
    }

    open = willOpen;
    sync();

    if (willOpen) {
      // After paint so focusables (close button) are visible.
      requestAnimationFrame(() => {
        const targets = getFocusable();
        const preferred = closeBtn && !closeBtn.hidden ? closeBtn : targets[0];
        preferred?.focus();
      });
    } else if (lastFocus) {
      lastFocus.focus();
      lastFocus = null;
    }
  };

  openBtn.addEventListener("click", () => setOpen(!open));
  closeBtn?.addEventListener("click", () => setOpen(false));
  backdrop?.addEventListener("click", () => setOpen(false));

  document.addEventListener("keydown", (e) => {
    if (!open || !media.matches) return;

    if (e.key === "Escape") {
      e.preventDefault();
      setOpen(false);
      return;
    }

    if (e.key !== "Tab") return;

    const targets = getFocusable();
    if (targets.length === 0) return;

    const first = targets[0];
    const last = targets[targets.length - 1];
    const active = document.activeElement;

    if (e.shiftKey) {
      if (active === first || !sidebar.contains(active)) {
        e.preventDefault();
        last.focus();
      }
    } else if (active === last || !sidebar.contains(active)) {
      e.preventDefault();
      first.focus();
    }
  });

  document.addEventListener("zest:help-opened", () => {
    if (open) setOpen(false);
  });

  media.addEventListener("change", () => {
    if (!media.matches && open) {
      open = false;
      sync();
      lastFocus = null;
    } else {
      sync();
    }
  });

  sidebar.querySelectorAll<HTMLAnchorElement>("a.zest-nav-link").forEach((link) => {
    link.addEventListener("click", () => {
      if (media.matches) setOpen(false);
    });
  });

  sync();
}
