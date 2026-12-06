/**
 * Admin nested nav — Light Able–style expand/collapse (no jQuery).
 * Markup: data-zest-nav-item / data-zest-nav-toggle / data-zest-nav-children on _AdminMenuNode.
 * Sibling accordion at each level; active branch stays open via SSR `is-open`.
 */

export function initNavMenu(): void {
  const root = document.querySelector<HTMLElement>("[data-zest-nav-panel] .zest-nav");
  if (!root) return;

  // Progressive enhancement: collapse inactive branches only after JS is ready.
  root.querySelectorAll<HTMLElement>("[data-zest-nav-item][data-zest-nav-has-children]").forEach((item) => {
    syncItem(item, item.classList.contains("is-open"));
  });
  root.setAttribute("data-zest-nav-ready", "true");

  root.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof Element)) return;

    const toggle = target.closest<HTMLElement>("[data-zest-nav-toggle]");
    if (!toggle || !root.contains(toggle)) return;

    const item = toggle.closest<HTMLElement>("[data-zest-nav-item][data-zest-nav-has-children]");
    if (!item || !root.contains(item)) return;

    // Link + chevron: only the toggle button collapses; label-as-button always toggles.
    if (toggle.tagName === "BUTTON" && toggle.classList.contains("zest-nav-arrow")) {
      event.preventDefault();
      event.stopPropagation();
    } else if (toggle.tagName === "BUTTON") {
      event.preventDefault();
    } else {
      return;
    }

    const willOpen = !item.classList.contains("is-open");
    if (willOpen) {
      closeSiblingItems(item);
    }
    syncItem(item, willOpen);
  });
}

function syncItem(item: HTMLElement, open: boolean): void {
  item.classList.toggle("is-open", open);
  item
    .querySelectorAll<HTMLElement>(
      ":scope > .zest-nav-item-head [data-zest-nav-toggle], :scope > [data-zest-nav-toggle]",
    )
    .forEach((btn) => {
      btn.setAttribute("aria-expanded", open ? "true" : "false");
    });

  const children = item.querySelector<HTMLElement>(":scope > [data-zest-nav-children]");
  if (!children) return;
  children.setAttribute("aria-hidden", open ? "false" : "true");
  if (open) {
    children.removeAttribute("inert");
    // Keep expanded branch visible inside the independent nav scroller.
    requestAnimationFrame(() => {
      item.scrollIntoView({ block: "nearest", inline: "nearest", behavior: "smooth" });
    });
  } else {
    children.setAttribute("inert", "");
  }
}

function closeSiblingItems(item: HTMLElement): void {
  const parent = item.parentElement;
  if (!parent) return;

  for (const sibling of Array.from(parent.children)) {
    if (!(sibling instanceof HTMLElement)) continue;
    if (sibling === item) continue;
    if (!sibling.matches("[data-zest-nav-item][data-zest-nav-has-children].is-open")) continue;
    syncItem(sibling, false);
  }
}
