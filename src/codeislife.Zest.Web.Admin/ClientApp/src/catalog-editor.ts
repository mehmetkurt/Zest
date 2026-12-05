/**
 * Katalog Detail DX — media picker satırları, JSON satır editörleri, gövde lite HTML.
 * Full WYSIWYG CPT / gallery marketplace OUT.
 */

type SpecRow = { label: string; value: string };
type GalleryRow = {
  title: string;
  caption: string;
  imageSrc: string;
  imageAlt: string;
  href: string;
};

function parseJsonArray<T>(raw: string, map: (item: unknown) => T | null): T[] {
  if (!raw.trim()) return [];
  try {
    const data = JSON.parse(raw) as unknown;
    if (!Array.isArray(data)) return [];
    return data.map(map).filter((x): x is T => x !== null);
  } catch {
    return [];
  }
}

function el<K extends keyof HTMLElementTagNameMap>(
  tag: K,
  className?: string,
  attrs?: Record<string, string>,
): HTMLElementTagNameMap[K] {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (attrs) {
    for (const [k, v] of Object.entries(attrs)) node.setAttribute(k, v);
  }
  return node;
}

function fieldInput(
  label: string,
  name: string,
  value: string,
  opts?: { placeholder?: string },
): HTMLLabelElement {
  const wrap = el("label", "zest-field");
  const span = el("span");
  span.textContent = label;
  const input = el("input", undefined, {
    type: "text",
    "data-row-field": name,
  });
  if (opts?.placeholder) input.placeholder = opts.placeholder;
  (input as HTMLInputElement).value = value;
  wrap.append(span, input);
  return wrap;
}

function enhanceMediaField(input: HTMLInputElement): void {
  if (input.dataset.zestCatalogEnhanced === "1") return;

  // Server-side `_CatalogMediaField` already rendered picker chrome.
  const ssrRow = input.closest(".zest-media-picker-row");
  if (ssrRow?.querySelector("[data-zest-media-picker]")) {
    input.dataset.zestCatalogEnhanced = "1";
    input.classList.add("zest-media-picker-input");
    return;
  }

  input.dataset.zestCatalogEnhanced = "1";

  const id =
    input.id ||
    `zest-cat-media-${input.name || "field"}-${Math.random().toString(36).slice(2, 7)}`;
  input.id = id;
  input.classList.add("zest-media-picker-input");

  const btn = el("button", "zest-btn", {
    type: "button",
    "data-zest-media-picker": "",
    "data-zest-media-picker-for": id,
    "data-zest-media-picker-value": "url",
  });
  btn.textContent = "Medya seç";

  const wrap = el("div", "zest-media-picker-row");
  const parent = input.parentElement;
  if (!parent) {
    input.insertAdjacentElement("afterend", btn);
    return;
  }

  if (parent.tagName === "LABEL") {
    const labelClone = parent;
    labelClone.replaceWith(wrap);
    wrap.append(labelClone, btn);
  } else {
    input.replaceWith(wrap);
    wrap.append(input, btn);
  }
}

function syncSpecs(list: HTMLElement, target: HTMLTextAreaElement): void {
  const rows = [...list.querySelectorAll<HTMLElement>("[data-spec-row]")]
    .map((row) => {
      const label =
        row.querySelector<HTMLInputElement>('[data-row-field="label"]')?.value.trim() ?? "";
      const value =
        row.querySelector<HTMLInputElement>('[data-row-field="value"]')?.value.trim() ?? "";
      return { label, value };
    })
    .filter((r) => r.label || r.value);
  target.value = rows.length === 0 ? "" : JSON.stringify(rows);
}

function renderSpecRow(item: SpecRow, list: HTMLElement, target: HTMLTextAreaElement): HTMLElement {
  const row = el("div", "zest-json-row", { "data-spec-row": "" });
  const grid = el("div", "zest-forms-grid");
  grid.append(
    fieldInput("Etiket", "label", item.label, { placeholder: "Malzeme" }),
    fieldInput("Değer", "value", item.value, { placeholder: "Galvaniz" }),
  );
  const remove = el("button", "zest-btn zest-btn-ghost", { type: "button" });
  remove.textContent = "Satır sil";
  remove.addEventListener("click", () => {
    row.remove();
    syncSpecs(list, target);
  });
  row.append(grid, remove);
  row.addEventListener("input", () => syncSpecs(list, target));
  return row;
}

function initSpecsBuilder(target: HTMLTextAreaElement): void {
  const host = el("div", "zest-json-builder", { "data-zest-json-builder": "specs" });
  const hint = el("p", "zest-meta");
  hint.textContent = "Özellik satırları — kayıtta otomatik birleştirilir.";
  const list = el("div", "zest-json-builder-list");
  const items = parseJsonArray(target.value, (raw) => {
    if (!raw || typeof raw !== "object") return null;
    const o = raw as Record<string, unknown>;
    return {
      label: String(o.label ?? o.Label ?? ""),
      value: String(o.value ?? o.Value ?? ""),
    };
  });
  if (items.length === 0) items.push({ label: "", value: "" });
  for (const item of items) list.appendChild(renderSpecRow(item, list, target));

  const add = el("button", "zest-btn", { type: "button" });
  add.textContent = "Özellik satırı ekle";
  add.addEventListener("click", () => {
    list.appendChild(renderSpecRow({ label: "", value: "" }, list, target));
    syncSpecs(list, target);
  });

  target.classList.add("zest-json-source");
  target.hidden = true;
  host.append(hint, list, add);
  target.insertAdjacentElement("afterend", host);
  syncSpecs(list, target);
}

function syncGallery(list: HTMLElement, target: HTMLTextAreaElement): void {
  const rows = [...list.querySelectorAll<HTMLElement>("[data-gallery-row]")]
    .map((row) => {
      const get = (k: string) =>
        row.querySelector<HTMLInputElement>(`[data-row-field="${k}"]`)?.value.trim() ?? "";
      return {
        title: get("title"),
        caption: get("caption"),
        imageSrc: get("imageSrc"),
        imageAlt: get("imageAlt"),
        href: get("href"),
      };
    })
    .filter((r) => r.title || r.imageSrc || r.caption);
  target.value = rows.length === 0 ? "" : JSON.stringify(rows);
}

function renderGalleryRow(
  item: GalleryRow,
  list: HTMLElement,
  target: HTMLTextAreaElement,
): HTMLElement {
  const row = el("div", "zest-json-row", { "data-gallery-row": "" });
  const grid = el("div", "zest-forms-grid");
  grid.append(
    fieldInput("Başlık", "title", item.title),
    fieldInput("Caption", "caption", item.caption),
  );

  const srcId = `zest-gallery-src-${Math.random().toString(36).slice(2, 8)}`;
  const srcLabel = el("label", "zest-field zest-field-wide");
  const srcSpan = el("span");
  srcSpan.textContent = "Görsel URL";
  const srcInput = el("input", "zest-media-picker-input", {
    id: srcId,
    type: "text",
    "data-row-field": "imageSrc",
    placeholder: "/media/…",
  });
  (srcInput as HTMLInputElement).value = item.imageSrc;
  srcLabel.append(srcSpan, srcInput);
  const pick = el("button", "zest-btn", {
    type: "button",
    "data-zest-media-picker": "",
    "data-zest-media-picker-for": srcId,
    "data-zest-media-picker-value": "url",
  });
  pick.textContent = "Medya seç";
  const mediaRow = el("div", "zest-media-picker-row zest-field-wide");
  mediaRow.append(srcLabel, pick);

  grid.append(
    mediaRow,
    fieldInput("Alt", "imageAlt", item.imageAlt),
    fieldInput("Href", "href", item.href, { placeholder: "/…" }),
  );

  const remove = el("button", "zest-btn zest-btn-ghost", { type: "button" });
  remove.textContent = "Satır sil";
  remove.addEventListener("click", () => {
    row.remove();
    syncGallery(list, target);
  });

  row.append(grid, remove);
  row.addEventListener("input", () => syncGallery(list, target));
  return row;
}

function initGalleryBuilder(target: HTMLTextAreaElement): void {
  const host = el("div", "zest-json-builder", { "data-zest-json-builder": "gallery" });
  const hint = el("p", "zest-meta");
  hint.textContent = "Galeri satırları — görsel için medya seçici kullanın.";
  const list = el("div", "zest-json-builder-list");
  const items = parseJsonArray(target.value, (raw) => {
    if (!raw || typeof raw !== "object") return null;
    const o = raw as Record<string, unknown>;
    return {
      title: String(o.title ?? ""),
      caption: String(o.caption ?? ""),
      imageSrc: String(o.imageSrc ?? o.src ?? ""),
      imageAlt: String(o.imageAlt ?? o.alt ?? ""),
      href: String(o.href ?? ""),
    };
  });
  if (items.length === 0)
    items.push({ title: "", caption: "", imageSrc: "", imageAlt: "", href: "" });

  for (const item of items) list.appendChild(renderGalleryRow(item, list, target));

  const add = el("button", "zest-btn", { type: "button" });
  add.textContent = "Galeri satırı ekle";
  add.addEventListener("click", () => {
    list.appendChild(
      renderGalleryRow(
        { title: "", caption: "", imageSrc: "", imageAlt: "", href: "" },
        list,
        target,
      ),
    );
    syncGallery(list, target);
  });

  target.classList.add("zest-json-source");
  target.hidden = true;
  host.append(hint, list, add);
  target.insertAdjacentElement("afterend", host);
  syncGallery(list, target);
}

function syncSlugs(list: HTMLElement, target: HTMLTextAreaElement): void {
  const slugs = [...list.querySelectorAll<HTMLInputElement>('[data-row-field="slug"]')]
    .map((i) => i.value.trim())
    .filter(Boolean);
  target.value = slugs.length === 0 ? "" : JSON.stringify(slugs);
}

function initSlugListBuilder(target: HTMLTextAreaElement): void {
  const host = el("div", "zest-json-builder", { "data-zest-json-builder": "slugs" });
  const hint = el("p", "zest-meta");
  hint.textContent = "İlgili ürünlerin adres (slug) listesi.";
  const list = el("div", "zest-json-builder-list");
  const items = parseJsonArray(target.value, (raw) =>
    typeof raw === "string" && raw.trim() ? raw.trim() : null,
  );
  if (items.length === 0) items.push("");

  const addRow = (slug: string) => {
    const row = el("div", "zest-json-row", { "data-slug-row": "" });
    const grid = el("div", "zest-forms-grid");
    grid.append(fieldInput("Slug", "slug", slug, { placeholder: "ornek-urun" }));
    const remove = el("button", "zest-btn zest-btn-ghost", { type: "button" });
    remove.textContent = "Satır sil";
    remove.addEventListener("click", () => {
      row.remove();
      syncSlugs(list, target);
    });
    row.append(grid, remove);
    row.addEventListener("input", () => syncSlugs(list, target));
    list.appendChild(row);
  };

  for (const slug of items) addRow(slug);

  const add = el("button", "zest-btn", { type: "button" });
  add.textContent = "Slug satırı ekle";
  add.addEventListener("click", () => {
    addRow("");
    syncSlugs(list, target);
  });

  target.classList.add("zest-json-source");
  target.hidden = true;
  host.append(hint, list, add);
  target.insertAdjacentElement("afterend", host);
  syncSlugs(list, target);
}

/** Güvenli HTML lite — contenteditable; script/event yok. */
function initBodyLite(textarea: HTMLTextAreaElement): void {
  if (textarea.dataset.zestBodyLite === "1") return;
  textarea.dataset.zestBodyLite = "1";

  const host = el("div", "zest-body-lite", { "data-zest-body-lite": "" });
  const toolbar = el("div", "zest-body-lite-toolbar");
  const bold = el("button", "zest-btn zest-btn-ghost", { type: "button", title: "Kalın" });
  bold.textContent = "B";
  const italic = el("button", "zest-btn zest-btn-ghost", { type: "button", title: "İtalik" });
  italic.textContent = "I";
  const link = el("button", "zest-btn zest-btn-ghost", { type: "button", title: "Bağlantı" });
  link.textContent = "Link";
  toolbar.append(bold, italic, link);

  const editor = el("div", "zest-body-lite-editor");
  editor.contentEditable = "true";
  editor.setAttribute("role", "textbox");
  editor.setAttribute("aria-multiline", "true");
  editor.innerHTML = textarea.value || "";

  const sync = () => {
    const clone = editor.cloneNode(true) as HTMLElement;
    clone.querySelectorAll("script,style,iframe,object,embed").forEach((n) => n.remove());
    clone.querySelectorAll("*").forEach((n) => {
      [...n.attributes].forEach((attr) => {
        if (attr.name.startsWith("on") || attr.name === "style") n.removeAttribute(attr.name);
      });
    });
    textarea.value = clone.innerHTML;
  };

  bold.addEventListener("click", () => {
    document.execCommand("bold");
    sync();
  });
  italic.addEventListener("click", () => {
    document.execCommand("italic");
    sync();
  });
  link.addEventListener("click", () => {
    const href = window.prompt("Bağlantı URL", "https://");
    if (!href) return;
    document.execCommand("createLink", false, href);
    sync();
  });
  editor.addEventListener("input", sync);

  const form = textarea.closest("form");
  form?.addEventListener("submit", sync);

  textarea.hidden = true;
  host.append(toolbar, editor);
  textarea.insertAdjacentElement("afterend", host);
}

export function initCatalogEditors(): void {
  const root = document.querySelector(".zest-catalog-admin");
  if (!root) return;

  root
    .querySelectorAll<HTMLInputElement>(
      'input[name="image"], input[name="ogImage"], input[name="og-image"], input[data-zest-field-kind="Media"]',
    )
    .forEach((input) => enhanceMediaField(input));

  root
    .querySelectorAll<HTMLTextAreaElement>(
      'textarea[name="specsJson"], textarea[name="specs-json"]',
    )
    .forEach(initSpecsBuilder);
  root
    .querySelectorAll<HTMLTextAreaElement>(
      'textarea[name="galleryJson"], textarea[name="gallery-json"]',
    )
    .forEach(initGalleryBuilder);
  root
    .querySelectorAll<HTMLTextAreaElement>(
      'textarea[name="relatedProductSlugs"], textarea[name="related-product-slugs"]',
    )
    .forEach(initSlugListBuilder);
  root
    .querySelectorAll<HTMLTextAreaElement>(
      'textarea[name="body"], textarea[data-zest-field-kind="RichText"]',
    )
    .forEach(initBodyLite);
}
