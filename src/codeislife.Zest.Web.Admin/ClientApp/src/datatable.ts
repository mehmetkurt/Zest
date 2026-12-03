/**
 * Zest Admin DataTable — TypeScript ES module (not jQuery DataTables).
 * Progressive enhancement for `[data-zest-datatable]`: search, filter, sort, paginate.
 * Keyboard basics: native buttons, aria-sort, labeled pager, aria-live info.
 */

type SortDir = "asc" | "desc";

interface DataTableState {
  search: string;
  filterKey: string | null;
  filterValue: string;
  sortKey: string | null;
  sortDir: SortDir;
  page: number;
  pageSize: number;
}

interface DataTableRow {
  el: HTMLElement;
  values: Record<string, string>;
  searchText: string;
}

function parsePageSize(root: HTMLElement): number {
  const raw = root.dataset.pageSize ?? "10";
  const n = Number.parseInt(raw, 10);
  return Number.isFinite(n) && n > 0 ? n : 10;
}

function collectRows(root: HTMLElement): DataTableRow[] {
  const nodes = root.querySelectorAll<HTMLElement>("[data-zest-dt-row]");
  return Array.from(nodes).map((el) => {
    const values: Record<string, string> = {};
    el.querySelectorAll<HTMLElement>("[data-zest-dt-col]").forEach((cell) => {
      const key = cell.dataset.zestDtCol;
      if (!key) return;
      values[key] = (cell.dataset.value ?? cell.textContent ?? "").trim();
    });

    const searchAttr = el.dataset.search?.trim();
    const searchText = (searchAttr && searchAttr.length > 0
      ? searchAttr
      : Object.values(values).join(" ") || (el.textContent ?? "")
    ).toLocaleLowerCase("tr");

    return { el, values, searchText };
  });
}

function compareValues(a: string, b: string, type: string, dir: SortDir): number {
  const mul = dir === "asc" ? 1 : -1;
  if (type === "number") {
    const na = Number.parseFloat(a.replace(",", "."));
    const nb = Number.parseFloat(b.replace(",", "."));
    const fa = Number.isFinite(na) ? na : 0;
    const fb = Number.isFinite(nb) ? nb : 0;
    return (fa - fb) * mul;
  }
  if (type === "date") {
    const ta = Date.parse(a);
    const tb = Date.parse(b);
    const fa = Number.isFinite(ta) ? ta : 0;
    const fb = Number.isFinite(tb) ? tb : 0;
    return (fa - fb) * mul;
  }
  return a.localeCompare(b, "tr", { sensitivity: "base", numeric: true }) * mul;
}

function renderPager(
  host: HTMLElement,
  page: number,
  pageCount: number,
  onPage: (next: number) => void,
): void {
  host.replaceChildren();
  if (pageCount <= 1) return;

  host.setAttribute("role", "navigation");
  host.setAttribute("aria-label", "Sayfalama");

  const addBtn = (
    label: string,
    target: number,
    opts?: { active?: boolean; disabled?: boolean; ariaLabel?: string },
  ) => {
    const btn = document.createElement("button");
    btn.type = "button";
    btn.className = "zest-dt-page-btn" + (opts?.active ? " is-active" : "");
    btn.textContent = label;
    btn.disabled = Boolean(opts?.disabled);
    btn.setAttribute("aria-label", opts?.ariaLabel ?? `Sayfa ${label}`);
    if (opts?.active) btn.setAttribute("aria-current", "page");
    btn.addEventListener("click", () => onPage(target));
    host.appendChild(btn);
  };

  addBtn("‹", page - 1, {
    disabled: page <= 1,
    ariaLabel: "Önceki sayfa",
  });
  const windowSize = 5;
  let start = Math.max(1, page - Math.floor(windowSize / 2));
  let end = Math.min(pageCount, start + windowSize - 1);
  start = Math.max(1, end - windowSize + 1);
  for (let p = start; p <= end; p += 1) {
    addBtn(String(p), p, { active: p === page, ariaLabel: `Sayfa ${p}` });
  }
  addBtn("›", page + 1, {
    disabled: page >= pageCount,
    ariaLabel: "Sonraki sayfa",
  });
}

function syncSortAria(buttons: HTMLButtonElement[], sortKey: string | null, sortDir: SortDir): void {
  for (const btn of buttons) {
    const key = btn.dataset.zestDtSort;
    const label = (btn.textContent ?? key ?? "Sütun").trim();
    const th = btn.closest("th");
    if (key === sortKey) {
      th?.setAttribute("aria-sort", sortDir === "asc" ? "ascending" : "descending");
      btn.setAttribute(
        "aria-label",
        `${label}, ${sortDir === "asc" ? "artan" : "azalan"} sıralı — sıralamayı değiştir`,
      );
    } else {
      th?.setAttribute("aria-sort", "none");
      btn.setAttribute("aria-label", `${label} — sırala`);
    }
  }
}

function bindDataTable(root: HTMLElement): void {
  const rows = collectRows(root);
  if (rows.length === 0) return;

  const searchInput = root.querySelector<HTMLInputElement>("[data-zest-dt-search]");
  const filterSelect = root.querySelector<HTMLSelectElement>("[data-zest-dt-filter]");
  const pageSizeSelect = root.querySelector<HTMLSelectElement>("[data-zest-dt-page-size]");
  const emptyEl = root.querySelector<HTMLElement>("[data-zest-dt-empty]");
  const infoEl = root.querySelector<HTMLElement>("[data-zest-dt-info]");
  const pagerEl = root.querySelector<HTMLElement>("[data-zest-dt-pager]");
  const sortButtons = Array.from(root.querySelectorAll<HTMLButtonElement>("[data-zest-dt-sort]"));

  if (infoEl && !infoEl.hasAttribute("aria-live")) {
    infoEl.setAttribute("aria-live", "polite");
  }

  const state: DataTableState = {
    search: "",
    filterKey: filterSelect?.dataset.zestDtFilter ?? null,
    filterValue: "",
    sortKey: null,
    sortDir: "asc",
    page: 1,
    pageSize: pageSizeSelect
      ? Number.parseInt(pageSizeSelect.value, 10) || parsePageSize(root)
      : parsePageSize(root),
  };

  const body = root.querySelector("tbody") ?? root.querySelector("[data-zest-dt-body]");

  const apply = () => {
    let filtered = rows.filter((row) => {
      if (state.search && !row.searchText.includes(state.search)) return false;
      if (state.filterKey && state.filterValue) {
        const cell = row.values[state.filterKey] ?? "";
        if (cell.toLocaleLowerCase("tr") !== state.filterValue.toLocaleLowerCase("tr")) {
          return false;
        }
      }
      return true;
    });

    if (state.sortKey) {
      const sortBtn = sortButtons.find((b) => b.dataset.zestDtSort === state.sortKey);
      const type = sortBtn?.dataset.type ?? "string";
      const key = state.sortKey;
      filtered = [...filtered].sort((a, b) =>
        compareValues(a.values[key] ?? "", b.values[key] ?? "", type, state.sortDir),
      );
    }

    const pageCount = Math.max(1, Math.ceil(filtered.length / state.pageSize));
    if (state.page > pageCount) state.page = pageCount;

    const start = (state.page - 1) * state.pageSize;
    const pageRows = filtered.slice(start, start + state.pageSize);
    const visible = new Set(pageRows.map((r) => r.el));

    for (const row of rows) {
      row.el.hidden = !visible.has(row.el);
    }

    if (body && state.sortKey) {
      for (const row of pageRows) {
        body.appendChild(row.el);
      }
    }

    if (emptyEl) {
      emptyEl.hidden = filtered.length > 0;
    }

    if (infoEl) {
      if (filtered.length === 0) {
        infoEl.textContent = "Kayıt yok";
      } else {
        const from = start + 1;
        const to = Math.min(start + state.pageSize, filtered.length);
        infoEl.textContent = `${from}–${to} / ${filtered.length}`;
      }
    }

    if (pagerEl) {
      renderPager(pagerEl, state.page, pageCount, (next) => {
        state.page = next;
        apply();
      });
    }

    for (const btn of sortButtons) {
      const key = btn.dataset.zestDtSort;
      btn.classList.toggle("is-asc", key === state.sortKey && state.sortDir === "asc");
      btn.classList.toggle("is-desc", key === state.sortKey && state.sortDir === "desc");
    }
    syncSortAria(sortButtons, state.sortKey, state.sortDir);
  };

  searchInput?.addEventListener("input", () => {
    state.search = searchInput.value.trim().toLocaleLowerCase("tr");
    state.page = 1;
    apply();
  });

  filterSelect?.addEventListener("change", () => {
    state.filterValue = filterSelect.value.trim();
    state.page = 1;
    apply();
  });

  pageSizeSelect?.addEventListener("change", () => {
    state.pageSize = Number.parseInt(pageSizeSelect.value, 10) || 10;
    state.page = 1;
    apply();
  });

  for (const btn of sortButtons) {
    btn.addEventListener("click", () => {
      const key = btn.dataset.zestDtSort;
      if (!key) return;
      if (state.sortKey === key) {
        state.sortDir = state.sortDir === "asc" ? "desc" : "asc";
      } else {
        state.sortKey = key;
        state.sortDir = "asc";
      }
      apply();
    });
  }

  root.setAttribute("data-zest-dt-ready", "true");
  apply();
}

export function initDataTables(scope: ParentNode = document): void {
  scope.querySelectorAll<HTMLElement>("[data-zest-datatable]").forEach(bindDataTable);
}
