/**
 * Admin mobile sidebar — left overlay drawer, escape, backdrop.
 * Markup: data-zest-nav-* on _AdminSidebar / _AdminHeader. Mutual exclusion with help.
 */

const MQ = "(max-width: 960px)";

export function initMobileNav(): void {
  const sidebar = document.querySelector<HTMLElement>("[data-zest-nav-panel]");
  const openBtn = document.querySelector<HTMLButtonElement>("[data-zest-nav-open]");
  const closeBtn = document.querySelector<HTMLButtonElement>("[data-zest-nav-close]");
  const backdrop = document.querySelector<HTMLElement>("[data-zest-nav-backdrop]");
  if (!sidebar || !openBtn) return;

  const body = document.body;
  const media = window.matchMedia(MQ);
  let open = false;

  const sync = () => {
    const mobile = media.matches;
    if (!mobile) open = false;

    body.classList.toggle("zest-nav-is-open", open && mobile);
    openBtn.setAttribute("aria-expanded", open && mobile ? "true" : "false");
    sidebar.setAttribute("aria-hidden", mobile && !open ? "true" : "false");

    if (backdrop) {
      backdrop.hidden = !(open && mobile);
    }

    if (closeBtn) {
      closeBtn.hidden = !mobile;
    }
  };

  const setOpen = (next: boolean) => {
    open = next && media.matches;
    if (open) {
      document.dispatchEvent(new CustomEvent("zest:nav-opened"));
    }
    sync();
  };

  openBtn.addEventListener("click", () => setOpen(!open));
  closeBtn?.addEventListener("click", () => setOpen(false));
  backdrop?.addEventListener("click", () => setOpen(false));

  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && open) setOpen(false);
  });

  document.addEventListener("zest:help-opened", () => {
    if (open) setOpen(false);
  });

  media.addEventListener("change", () => sync());

  sidebar.querySelectorAll<HTMLAnchorElement>("a.zest-nav-link").forEach((link) => {
    link.addEventListener("click", () => {
      if (media.matches) setOpen(false);
    });
  });

  sync();
}
