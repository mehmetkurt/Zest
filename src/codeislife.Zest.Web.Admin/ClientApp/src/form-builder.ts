type FormFieldDto = {
  key: string;
  label: string;
  fieldType: string;
  required: boolean;
  placeholder?: string | null;
  options?: string[];
  sortOrder: number;
};

type FormDefinitionDto = {
  id: string;
  name: string;
  slug: string;
  description?: string | null;
  isPublished: boolean;
  fields: FormFieldDto[];
};

const FIELD_TYPES = ["Text", "TextArea", "Email", "Number", "Checkbox", "Select"] as const;

type FieldDraft = {
  uid: string;
  key: string;
  label: string;
  fieldType: string;
  required: boolean;
  placeholder: string;
  optionsText: string;
};

function nextUid(): string {
  return `f-${Math.random().toString(36).slice(2, 10)}`;
}

function toDraft(field: FormFieldDto): FieldDraft {
  return {
    uid: nextUid(),
    key: field.key ?? "",
    label: field.label ?? "",
    fieldType: field.fieldType || "Text",
    required: Boolean(field.required),
    placeholder: field.placeholder ?? "",
    optionsText: (field.options ?? []).join(" | ")
  };
}

function emptyDraft(sortHint: number): FieldDraft {
  return {
    uid: nextUid(),
    key: `alan-${sortHint}`,
    label: `Alan ${sortHint}`,
    fieldType: "Text",
    required: false,
    placeholder: "",
    optionsText: ""
  };
}

function parseInitial(raw: string): FormDefinitionDto {
  const parsed = JSON.parse(raw) as FormDefinitionDto;
  if (!parsed?.id || !Array.isArray(parsed.fields)) {
    throw new Error("Form builder başlangıç verisi geçersiz.");
  }
  return parsed;
}

function readDraftsFromDom(list: HTMLElement): FieldDraft[] {
  return Array.from(list.querySelectorAll<HTMLElement>("[data-field-row]")).map((row) => ({
    uid: row.dataset.uid ?? nextUid(),
    key: row.querySelector<HTMLInputElement>('[data-field="key"]')?.value.trim() ?? "",
    label: row.querySelector<HTMLInputElement>('[data-field="label"]')?.value.trim() ?? "",
    fieldType: row.querySelector<HTMLSelectElement>('[data-field="fieldType"]')?.value ?? "Text",
    required: row.querySelector<HTMLInputElement>('[data-field="required"]')?.checked ?? false,
    placeholder: row.querySelector<HTMLInputElement>('[data-field="placeholder"]')?.value.trim() ?? "",
    optionsText: row.querySelector<HTMLInputElement>('[data-field="options"]')?.value.trim() ?? ""
  }));
}

function draftsToPayload(drafts: FieldDraft[]): FormFieldDto[] {
  return drafts.map((draft, index) => {
    const options =
      draft.fieldType === "Select"
        ? draft.optionsText
            .split("|")
            .map((part) => part.trim())
            .filter(Boolean)
        : [];

    return {
      key: draft.key,
      label: draft.label,
      fieldType: draft.fieldType,
      required: draft.required,
      placeholder: draft.placeholder || null,
      options,
      sortOrder: index + 1
    };
  });
}

function createFieldRow(draft: FieldDraft): HTMLElement {
  const row = document.createElement("article");
  row.className = "zest-forms-builder-row";
  row.dataset.fieldRow = "true";
  row.dataset.uid = draft.uid;

  const typeOptions = FIELD_TYPES.map(
    (type) =>
      `<option value="${type}" ${draft.fieldType === type ? "selected" : ""}>${type}</option>`
  ).join("");

  row.innerHTML = `
    <div class="zest-forms-builder-row-grid">
      <label class="zest-field">
        <span>Key</span>
        <input type="text" data-field="key" value="${escapeAttr(draft.key)}" required />
      </label>
      <label class="zest-field">
        <span>Etiket</span>
        <input type="text" data-field="label" value="${escapeAttr(draft.label)}" required />
      </label>
      <label class="zest-field">
        <span>Tip</span>
        <select data-field="fieldType">${typeOptions}</select>
      </label>
      <label class="zest-field zest-field-check zest-forms-builder-required">
        <input type="checkbox" data-field="required" ${draft.required ? "checked" : ""} />
        <span>Zorunlu</span>
      </label>
      <label class="zest-field">
        <span>Placeholder</span>
        <input type="text" data-field="placeholder" value="${escapeAttr(draft.placeholder)}" />
      </label>
      <label class="zest-field zest-forms-builder-options">
        <span>Seçenekler (Select: a | b)</span>
        <input type="text" data-field="options" value="${escapeAttr(draft.optionsText)}" placeholder="Satış | Destek" />
      </label>
    </div>
    <div class="zest-forms-builder-row-actions">
      <button type="button" class="zest-btn" data-action="move-up" title="Yukarı">↑</button>
      <button type="button" class="zest-btn" data-action="move-down" title="Aşağı">↓</button>
      <button type="button" class="zest-btn zest-btn-danger" data-action="remove">Kaldır</button>
    </div>
  `;

  syncOptionsVisibility(row);
  return row;
}

function syncOptionsVisibility(row: HTMLElement): void {
  const type = row.querySelector<HTMLSelectElement>('[data-field="fieldType"]')?.value ?? "Text";
  const optionsLabel = row.querySelector<HTMLElement>(".zest-forms-builder-options");
  if (optionsLabel) {
    optionsLabel.hidden = type !== "Select";
  }
}

function escapeAttr(value: string): string {
  return value
    .replaceAll("&", "&amp;")
    .replaceAll('"', "&quot;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;");
}

function setStatus(el: HTMLElement | null, text: string, kind: "ok" | "error" | "info" = "info"): void {
  if (!el) return;
  el.textContent = text;
  el.className = "zest-forms-builder-status";
  if (kind === "ok") el.classList.add("zest-flash", "zest-flash-ok");
  if (kind === "error") el.classList.add("zest-flash", "zest-flash-error");
}

async function saveForm(
  apiBase: string,
  formId: string,
  body: {
    name: string;
    slug: string;
    description: string | null;
    publish: boolean | null;
    fields: FormFieldDto[];
  }
): Promise<FormDefinitionDto> {
  const response = await fetch(`${apiBase}/${formId}`, {
    method: "PUT",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json"
    },
    credentials: "same-origin",
    body: JSON.stringify(body)
  });

  if (response.status === 403) {
    throw new Error("Yayınlama yetkisi yok (edit ≠ publish).");
  }

  if (!response.ok) {
    let message = `Kayıt başarısız (${response.status})`;
    try {
      const payload = (await response.json()) as { error?: string };
      if (payload?.error) message = payload.error;
    } catch {
      /* ignore parse */
    }
    throw new Error(message);
  }

  return (await response.json()) as FormDefinitionDto;
}

function mountBuilder(root: HTMLElement): void {
  const formId = root.getAttribute("data-form-id");
  const apiBase = root.getAttribute("data-api-base") || "/admin/api/forms";
  const canPublish = root.getAttribute("data-can-publish") === "true";
  const initialNode = root.querySelector<HTMLScriptElement>("[data-zest-form-initial]");
  const app = root.querySelector<HTMLElement>("[data-zest-form-builder-app]");
  const ssr = root.querySelector<HTMLElement>("[data-zest-form-builder-ssr]");

  if (!formId || !initialNode || !app) return;

  let initial: FormDefinitionDto;
  try {
    initial = parseInitial(initialNode.textContent?.trim() || "{}");
  } catch (error) {
    console.error(error);
    return;
  }

  if (ssr) ssr.hidden = true;
  app.hidden = false;

  const drafts = initial.fields.map(toDraft);
  if (drafts.length === 0) drafts.push(emptyDraft(1));

  app.innerHTML = `
    <h2 class="zest-forms-section-title">Form düzenle</h2>
    <div class="zest-forms-grid zest-forms-builder-meta">
      <label class="zest-field">
        <span>Ad</span>
        <input type="text" data-meta="name" value="${escapeAttr(initial.name)}" required />
      </label>
      <label class="zest-field">
        <span>Slug</span>
        <input type="text" data-meta="slug" value="${escapeAttr(initial.slug)}" />
      </label>
      <label class="zest-field zest-field-wide">
        <span>Açıklama</span>
        <input type="text" data-meta="description" value="${escapeAttr(initial.description ?? "")}" />
      </label>
      ${
        canPublish
          ? `<label class="zest-field zest-field-check">
              <input type="checkbox" data-meta="publish" ${initial.isPublished ? "checked" : ""} />
              <span>Yayınla (Public submit açık)</span>
            </label>`
          : `<p class="zest-meta zest-field-wide" data-meta="publish-note">
              Yayın durumu: ${initial.isPublished ? "yayında" : "taslak"} — değiştirme yetkisi yok (edit ≠ publish).
            </p>`
      }
    </div>
    <div class="zest-forms-builder-fields-head">
      <h3 class="zest-forms-section-title">Alanlar</h3>
      <button type="button" class="zest-btn" data-action="add-field">Alan ekle</button>
    </div>
    <div class="zest-forms-builder-list" data-field-list></div>
    <div class="zest-forms-builder-footer">
      <button type="button" class="zest-btn zest-btn-primary" data-action="save">Kaydet</button>
      <p class="zest-forms-builder-status" data-status aria-live="polite"></p>
    </div>
  `;

  const list = app.querySelector<HTMLElement>("[data-field-list]");
  const status = app.querySelector<HTMLElement>("[data-status]");
  if (!list) return;

  const renderList = (items: FieldDraft[]) => {
    list.replaceChildren(...items.map(createFieldRow));
  };

  renderList(drafts);

  app.addEventListener("change", (event) => {
    const target = event.target;
    if (!(target instanceof HTMLElement)) return;
    const row = target.closest<HTMLElement>("[data-field-row]");
    if (row && target.matches('[data-field="fieldType"]')) {
      syncOptionsVisibility(row);
    }
  });

  app.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof HTMLElement)) return;
    const actionBtn = target.closest<HTMLElement>("[data-action]");
    if (!actionBtn) return;

    const action = actionBtn.getAttribute("data-action");
    if (action === "add-field") {
      const current = readDraftsFromDom(list);
      current.push(emptyDraft(current.length + 1));
      renderList(current);
      setStatus(status, "Yeni alan eklendi — kaydetmeyi unutmayın.", "info");
      return;
    }

    const row = actionBtn.closest<HTMLElement>("[data-field-row]");
    if (!row) {
      if (action === "save") {
        void (async () => {
          const name = app.querySelector<HTMLInputElement>('[data-meta="name"]')?.value.trim() ?? "";
          const slug = app.querySelector<HTMLInputElement>('[data-meta="slug"]')?.value.trim() ?? "";
          const description =
            app.querySelector<HTMLInputElement>('[data-meta="description"]')?.value.trim() || null;
          const publishInput = app.querySelector<HTMLInputElement>('[data-meta="publish"]');
          const publish = canPublish ? Boolean(publishInput?.checked) : null;
          const fields = draftsToPayload(readDraftsFromDom(list));

          if (!name) {
            setStatus(status, "Form adı gerekli.", "error");
            return;
          }
          if (fields.length === 0) {
            setStatus(status, "En az bir alan gerekli.", "error");
            return;
          }
          if (fields.some((f) => !f.key || !f.label)) {
            setStatus(status, "Her alanın key ve etiketi dolu olmalı.", "error");
            return;
          }
          if (fields.some((f) => f.fieldType === "Select" && (f.options?.length ?? 0) === 0)) {
            setStatus(status, "Select alanları için en az bir seçenek girin.", "error");
            return;
          }

          actionBtn.setAttribute("disabled", "true");
          setStatus(status, "Kaydediliyor…", "info");
          try {
            const saved = await saveForm(apiBase, formId, {
              name,
              slug,
              description,
              publish,
              fields
            });
            renderList(saved.fields.map(toDraft));
            const nameInput = app.querySelector<HTMLInputElement>('[data-meta="name"]');
            const slugInput = app.querySelector<HTMLInputElement>('[data-meta="slug"]');
            const descInput = app.querySelector<HTMLInputElement>('[data-meta="description"]');
            if (nameInput) nameInput.value = saved.name;
            if (slugInput) slugInput.value = saved.slug;
            if (descInput) descInput.value = saved.description ?? "";
            if (publishInput) publishInput.checked = saved.isPublished;
            const note = app.querySelector<HTMLElement>('[data-meta="publish-note"]');
            if (note) {
              note.textContent = `Yayın durumu: ${saved.isPublished ? "yayında" : "taslak"} — değiştirme yetkisi yok (edit ≠ publish).`;
            }
            const title = document.querySelector(".zest-header-title");
            if (title) title.textContent = saved.name;
            setStatus(status, "Form kaydedildi.", "ok");
          } catch (error) {
            const message = error instanceof Error ? error.message : "Kayıt başarısız.";
            setStatus(status, message, "error");
          } finally {
            actionBtn.removeAttribute("disabled");
          }
        })();
      }
      return;
    }

    const current = readDraftsFromDom(list);
    const index = current.findIndex((item) => item.uid === row.dataset.uid);
    if (index < 0) return;

    if (action === "remove") {
      if (current.length <= 1) {
        setStatus(status, "En az bir alan kalmalı.", "error");
        return;
      }
      current.splice(index, 1);
      renderList(current);
      setStatus(status, "Alan kaldırıldı — kaydetmeyi unutmayın.", "info");
      return;
    }

    if (action === "move-up" && index > 0) {
      const [item] = current.splice(index, 1);
      current.splice(index - 1, 0, item);
      renderList(current);
      return;
    }

    if (action === "move-down" && index < current.length - 1) {
      const [item] = current.splice(index, 1);
      current.splice(index + 1, 0, item);
      renderList(current);
    }
  });
}

/** Admin Forms detail — progressive enhancement (alan ekle/çıkar/kaydet). */
export function initFormBuilder(): void {
  document.querySelectorAll<HTMLElement>("[data-zest-form-builder]").forEach(mountBuilder);
}
