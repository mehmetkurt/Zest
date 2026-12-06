type MediaVariantDto = {
  name: string;
  contentType: string;
  sizeBytes: number;
  contentUrl: string;
};

type MediaAssetDto = {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  contentUrl: string;
  thumbUrl?: string;
  mediumUrl?: string;
  variants?: MediaVariantDto[];
  altText?: string | null;
  altMissing?: boolean;
  title?: string | null;
  warnings?: string[];
};

const apiBase = "/admin/api/media";

function formatSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

function isImage(contentType: string): boolean {
  return contentType.toLowerCase().startsWith("image/");
}

async function fetchAssets(): Promise<MediaAssetDto[]> {
  const response = await fetch(apiBase, { headers: { Accept: "application/json" } });
  if (!response.ok) throw new Error(`Medya listesi alınamadı (${response.status})`);
  return (await response.json()) as MediaAssetDto[];
}

function renderCard(asset: MediaAssetDto, { selectable = false } = {}): HTMLLIElement {
  const li = document.createElement("li");
  li.className = "zest-media-card";
  li.dataset.mediaId = asset.id;
  li.dataset.mediaName = asset.fileName;
  li.dataset.mediaType = asset.contentType;
  li.dataset.mediaUrl = asset.contentUrl;
  const thumbUrl = asset.thumbUrl || asset.contentUrl;
  li.dataset.mediaThumb = thumbUrl;
  if (asset.mediumUrl) li.dataset.mediaMedium = asset.mediumUrl;
  li.dataset.mediaAltMissing = asset.altMissing ? "true" : "false";

  const thumb = document.createElement("div");
  thumb.className = "zest-media-thumb";
  if (isImage(asset.contentType)) {
    const img = document.createElement("img");
    img.src = thumbUrl;
    img.alt = asset.altText || asset.fileName;
    img.loading = "lazy";
    thumb.appendChild(img);
  } else {
    const icon = document.createElement("span");
    icon.className = "zest-media-file-icon";
    icon.setAttribute("aria-hidden", "true");
    icon.textContent = "DOC";
    thumb.appendChild(icon);
  }

  const meta = document.createElement("div");
  meta.className = "zest-media-meta";
  const name = document.createElement("strong");
  name.className = "zest-media-name";
  name.textContent = asset.fileName;
  const size = document.createElement("span");
  size.className = "zest-media-size";
  size.textContent = formatSize(asset.sizeBytes);
  meta.append(name, size);
  if (asset.altMissing) {
    const warn = document.createElement("span");
    warn.className = "zest-media-alt-warn";
    warn.dataset.mediaAltWarn = "";
    warn.title = "Alt metin önerilir";
    warn.textContent = "Alt eksik";
    meta.appendChild(warn);
  }

  li.append(thumb, meta);

  if (selectable) {
    li.tabIndex = 0;
    li.classList.add("is-selectable");
  } else {
    if (isImage(asset.contentType)) {
      const regen = document.createElement("button");
      regen.type = "button";
      regen.className = "zest-btn zest-media-regenerate";
      regen.dataset.zestMediaRegenerate = asset.id;
      regen.title = "WebP varyantlarını yenile";
      regen.textContent = "Yenile";
      li.appendChild(regen);
    }
    const del = document.createElement("button");
    del.type = "button";
    del.className = "zest-btn zest-btn-danger zest-media-delete";
    del.dataset.zestMediaDelete = asset.id;
    del.textContent = "Sil";
    li.appendChild(del);
  }

  return li;
}

function refreshGrid(assets: MediaAssetDto[]): void {
  const grid = document.querySelector<HTMLElement>("[data-zest-media-grid]");
  if (!grid) return;
  grid.replaceChildren();
  if (assets.length === 0) {
    const empty = document.createElement("li");
    empty.className = "zest-media-empty";
    empty.dataset.zestMediaEmpty = "";
    empty.textContent = "Henüz medya yok. Bir dosya yükleyin.";
    grid.appendChild(empty);
    return;
  }
  for (const asset of assets) {
    grid.appendChild(renderCard(asset));
  }
}

async function uploadFromForm(form: HTMLFormElement): Promise<void> {
  const fileInput = form.querySelector<HTMLInputElement>('input[type="file"]');
  const file = fileInput?.files?.[0];
  if (!file) return;

  const body = new FormData();
  body.append("file", file);
  const alt = form.querySelector<HTMLInputElement>('input[name="altText"]');
  if (alt?.value) body.append("altText", alt.value);

  const response = await fetch(apiBase, { method: "POST", body });
  if (!response.ok) throw new Error(`Yükleme başarısız (${response.status})`);

  const created = (await response.json()) as MediaAssetDto;
  const status = document.querySelector<HTMLElement>("[data-zest-media-upload-status]");
  if (status) {
    if (created.warnings?.includes("alt-text-recommended")) {
      status.hidden = false;
      status.textContent =
        "Yüklendi — görsel için alt metin önerilir (SEO/a11y). Yükleme engellenmedi.";
    } else {
      status.hidden = true;
      status.textContent = "";
    }
  }

  form.reset();
  const assets = await fetchAssets();
  refreshGrid(assets);
}

async function deleteAsset(id: string): Promise<void> {
  const response = await fetch(`${apiBase}/${id}`, { method: "DELETE" });
  if (!response.ok && response.status !== 404) {
    throw new Error(`Silme başarısız (${response.status})`);
  }
  const assets = await fetchAssets();
  refreshGrid(assets);
}

async function regenerateAsset(id: string, force = true): Promise<void> {
  const qs = force ? "?force=true" : "";
  const response = await fetch(`${apiBase}/${id}/regenerate${qs}`, { method: "POST" });
  if (!response.ok) {
    throw new Error(`Varyant yenileme başarısız (${response.status})`);
  }
  const assets = await fetchAssets();
  refreshGrid(assets);
}

function ensurePickerDialog(): { dialog: HTMLDialogElement; body: HTMLElement } | null {
  let dialog = document.querySelector<HTMLDialogElement>("[data-zest-media-dialog]");
  if (!dialog) {
    dialog = document.createElement("dialog");
    dialog.className = "zest-media-dialog";
    dialog.dataset.zestMediaDialog = "";
    dialog.innerHTML = `
      <form method="dialog" class="zest-media-dialog-chrome">
        <header class="zest-media-dialog-header">
          <h2>Medya seç</h2>
          <button type="submit" class="zest-btn" value="cancel" aria-label="Kapat">Kapat</button>
        </header>
        <div class="zest-media-dialog-body" data-zest-media-dialog-body>
          <p class="zest-meta">Yükleniyor…</p>
        </div>
      </form>`;
    document.body.appendChild(dialog);
  }

  const body = dialog.querySelector<HTMLElement>("[data-zest-media-dialog-body]");
  return body ? { dialog, body } : null;
}

function resolvePickerValue(trigger: HTMLElement, asset: MediaAssetDto): string {
  const mode = (trigger.getAttribute("data-zest-media-picker-value") || "id").toLowerCase();
  if (mode === "url" || mode === "contenturl")
    return asset.contentUrl || asset.mediumUrl || asset.thumbUrl || asset.id;
  if (mode === "medium")
    return asset.mediumUrl || asset.contentUrl || asset.id;
  if (mode === "thumb")
    return asset.thumbUrl || asset.contentUrl || asset.id;
  return asset.id;
}

async function openPicker(trigger: HTMLElement): Promise<void> {
  const host = ensurePickerDialog();
  if (!host) return;
  const { dialog, body } = host;

  const targetId = trigger.getAttribute("data-zest-media-picker-for");
  const target = targetId
    ? document.getElementById(targetId)
    : document.querySelector<HTMLElement>("[data-zest-media-picker-target]");

  body.replaceChildren();
  const loading = document.createElement("p");
  loading.className = "zest-meta";
  loading.textContent = "Yükleniyor…";
  body.appendChild(loading);
  dialog.showModal();

  try {
    const assets = await fetchAssets();
    body.replaceChildren();
    if (assets.length === 0) {
      const empty = document.createElement("p");
      empty.className = "zest-meta";
      empty.textContent = "Kütüphanede medya yok.";
      body.appendChild(empty);
      return;
    }

    const list = document.createElement("ul");
    list.className = "zest-media-grid zest-media-grid-picker";
    for (const asset of assets) {
      const card = renderCard(asset, { selectable: true });
      const pick = () => {
        const value = resolvePickerValue(trigger, asset);
        if (target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement) {
          target.value = value;
        } else if (target) {
          target.textContent = value;
        }
        target?.dispatchEvent(
          new CustomEvent("zest:media-selected", {
            bubbles: true,
            detail: { asset, value },
          }),
        );
        dialog.close("ok");
      };
      card.addEventListener("click", pick);
      card.addEventListener("keydown", (event) => {
        if (event.key === "Enter" || event.key === " ") {
          event.preventDefault();
          pick();
        }
      });
      list.appendChild(card);
    }
    body.appendChild(list);
  } catch (error) {
    body.replaceChildren();
    const err = document.createElement("p");
    err.className = "zest-meta";
    err.textContent = error instanceof Error ? error.message : "Picker açılamadı.";
    body.appendChild(err);
  }
}

/** Katalog / ayarlar — shell genelinde media picker (dialog layout’ta). */
export function initMediaPicker(): void {
  document.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof Element)) return;
    const pickerBtn = target.closest<HTMLElement>("[data-zest-media-picker]");
    if (!pickerBtn) return;
    // Kütüphane root’undaki tıklamalar library handler’a bırakılır (çift open yok).
    if (pickerBtn.closest("[data-zest-media-library]")) return;
    void openPicker(pickerBtn);
  });
}

export function initMediaLibrary(): void {
  const root = document.querySelector("[data-zest-media-library]");
  if (!root) return;

  const uploadForm = root.querySelector<HTMLFormElement>("[data-zest-media-upload]");
  uploadForm?.addEventListener("submit", (event) => {
    event.preventDefault();
    void uploadFromForm(uploadForm).catch((error: unknown) => {
      console.error(error);
      window.alert(error instanceof Error ? error.message : "Yükleme başarısız");
    });
  });

  root.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof Element)) return;

    const regenBtn = target.closest<HTMLElement>("[data-zest-media-regenerate]");
    if (regenBtn) {
      const id = regenBtn.getAttribute("data-zest-media-regenerate");
      if (!id) return;
      void regenerateAsset(id, true).catch((error: unknown) => {
        console.error(error);
        window.alert(error instanceof Error ? error.message : "Yenileme başarısız");
      });
      return;
    }

    const deleteBtn = target.closest<HTMLElement>("[data-zest-media-delete]");
    if (deleteBtn) {
      const id = deleteBtn.getAttribute("data-zest-media-delete");
      if (!id) return;
      if (!window.confirm("Bu medyayı silmek istiyor musunuz?")) return;
      void deleteAsset(id).catch((error: unknown) => {
        console.error(error);
        window.alert(error instanceof Error ? error.message : "Silme başarısız");
      });
      return;
    }

    const pickerBtn = target.closest<HTMLElement>("[data-zest-media-picker]");
    if (pickerBtn) {
      void openPicker(pickerBtn);
    }
  });
}
