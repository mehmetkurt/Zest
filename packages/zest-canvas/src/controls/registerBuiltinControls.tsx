import { useEffect, useState } from "react";
import { RelationPicker } from "../components/RelationPicker";
import { relatedPathSuggestions } from "../lib/relatedPaths";
import { fetchRelatedPaths } from "../lib/relationApi";
import { ALIGN_OPTIONS } from "../widgets/types";
import { propertyControls } from "./registry";
import type { Config, PropertyControlProps } from "./types";

function asString(value: unknown, fallback = ""): string {
  if (value == null) return fallback;
  return String(value);
}

function asBool(value: unknown): boolean {
  if (typeof value === "boolean") return value;
  if (typeof value === "string") {
    const v = value.trim().toLowerCase();
    return v === "true" || v === "1" || v === "yes";
  }
  return Boolean(value);
}

function asNumber(value: unknown, fallback = 0): number {
  const n = typeof value === "number" ? value : Number(value);
  return Number.isFinite(n) ? n : fallback;
}

function textControl({ field, config, onPatch }: PropertyControlProps) {
  const key = field.key;
  return (
    <label className="zc-field">
      <span>{field.label}</span>
      <input
        value={asString(config[key])}
        onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
      />
      {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
    </label>
  );
}

function mediaControl({ field, config, onPatch, onOpenMedia }: PropertyControlProps) {
  const src = asString(config.src);
  const mediaId = asString(config.mediaId);
  return (
    <div className="zc-field">
      <span>{field.label}</span>
      {src ? (
        <div className="zc-media-preview">
          <img src={src} alt={asString(config.alt)} />
        </div>
      ) : null}
      <p className="zc-media-meta-line">
        {mediaId ? `Seçili: ${mediaId.slice(0, 8)}…` : "Medya seçilmedi"}
      </p>
      <div className="zc-field-actions">
        <button
          type="button"
          className="zc-btn zc-btn-secondary"
          onClick={() => onOpenMedia?.()}
        >
          Medyadan seç
        </button>
        {src ? (
          <button
            type="button"
            className="zc-chip"
            onClick={() => onPatch({ ...config, src: "", mediaId: "" })}
          >
            Temizle
          </button>
        ) : null}
      </div>
    </div>
  );
}

function RelationControl({ field, config, onPatch }: PropertyControlProps) {
  const key = field.key;
  const relation = field.relation ?? "catalog";
  const value = asString(config[key]);
  const [open, setOpen] = useState(false);

  return (
    <div className="zc-field">
      <span>
        {field.label}
        <span className="zc-field-hint"> · {relation}</span>
      </span>
      <p className="zc-media-meta-line">
        {value ? `Seçili: ${value}` : "Kayıt seçilmedi"}
      </p>
      <div className="zc-field-actions">
        <button
          type="button"
          className="zc-btn zc-btn-secondary"
          onClick={() => setOpen(true)}
        >
          Listeden seç
        </button>
        {value ? (
          <button
            type="button"
            className="zc-chip"
            onClick={() => onPatch({ ...config, [key]: "" })}
          >
            Temizle
          </button>
        ) : null}
      </div>
      <input
        className="zc-relation-manual"
        value={value}
        placeholder="slug (manuel)"
        onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
        aria-label={`${field.label} slug`}
      />
      {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
      <RelationPicker
        open={open}
        target={relation}
        title={`${field.label} seç`}
        onClose={() => setOpen(false)}
        onSelect={(item) => onPatch({ ...config, [key]: item.value })}
      />
    </div>
  );
}

function RelatedControl({ field, config, onPatch }: PropertyControlProps) {
  const key = field.key;
  const relation = field.relation ?? "product";
  const value = asString(config[key]);
  const [paths, setPaths] = useState<string[]>(() =>
    relatedPathSuggestions(relation),
  );

  useEffect(() => {
    const ac = new AbortController();
    void fetchRelatedPaths(relation, ac.signal)
      .then((list) => {
        if (!ac.signal.aborted && list.length > 0) setPaths(list);
      })
      .catch(() => {
        /* FE fallback already set */
      });
    return () => ac.abort();
  }, [relation]);

  return (
    <div className="zc-field">
      <span>{field.label}</span>
      <div className="zc-related-paths" role="listbox" aria-label={field.label}>
        {paths.map((path) => (
          <button
            key={path}
            type="button"
            role="option"
            aria-selected={value === path}
            className={`zc-chip${value === path ? " is-active" : ""}`}
            onClick={() => onPatch({ ...config, [key]: path })}
          >
            {path}
          </button>
        ))}
      </div>
      <input
        value={value}
        placeholder="örn. product.slug"
        onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
        aria-label={`${field.label} yolu`}
      />
      <span className="zc-field-hint">
        {field.hint ?? "Noktalı alan yolu (kolon üretmez; model builder yok)"}
      </span>
    </div>
  );
}

function listControl({ field, config, onPatch }: PropertyControlProps) {
  const key = field.key;
  const raw = config[key];
  const text =
    typeof raw === "string"
      ? raw
      : raw == null
        ? "[]"
        : JSON.stringify(raw, null, 2);
  return (
    <label className="zc-field">
      <span>{field.label}</span>
      <textarea
        rows={6}
        value={text}
        onChange={(e) => {
          const v = e.target.value;
          try {
            const parsed = JSON.parse(v) as unknown;
            onPatch({ ...config, [key]: parsed });
          } catch {
            onPatch({ ...config, [key]: v });
          }
        }}
      />
      <span className="zc-field-hint">
        {field.hint ?? "JSON dizi — tekrarlayan öğeler"}
      </span>
    </label>
  );
}

let registered = false;

export function registerBuiltinPropertyControls(): void {
  if (registered) return;
  registered = true;

  propertyControls.register("text", textControl);
  propertyControls.register("url", textControl);
  propertyControls.register("textarea", ({ field, config, onPatch }) => (
    <label className="zc-field">
      <span>{field.label}</span>
      <textarea
        rows={4}
        value={asString(config[field.key])}
        onChange={(e) => onPatch({ ...config, [field.key]: e.target.value })}
      />
    </label>
  ));
  propertyControls.register("media", mediaControl);
  propertyControls.register("boolean", ({ field, config, onPatch }) => {
    const checked = asBool(config[field.key]);
    return (
      <label className="zc-field zc-field-toggle">
        <span className="zc-field-toggle-row">
          <input
            type="checkbox"
            checked={checked}
            onChange={(e) =>
              onPatch({ ...config, [field.key]: e.target.checked })
            }
          />
          <span>{field.label}</span>
        </span>
        {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
      </label>
    );
  });
  propertyControls.register("align", ({ field, config, onPatch }) => {
    const options = field.options?.length ? field.options : ALIGN_OPTIONS;
    const value = asString(config[field.key], "left");
    return (
      <fieldset className="zc-field zc-field-align">
        <legend>{field.label}</legend>
        <div className="zc-align-group" role="radiogroup" aria-label={field.label}>
          {options.map((opt) => (
            <button
              key={opt.value}
              type="button"
              role="radio"
              aria-checked={value === opt.value}
              className={`zc-align-btn${value === opt.value ? " is-active" : ""}`}
              onClick={() => onPatch({ ...config, [field.key]: opt.value })}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </fieldset>
    );
  });
  propertyControls.register("select", selectControl);
  propertyControls.register("icon", selectControl);
  propertyControls.register("color", ({ field, config, onPatch }) => {
    const value = asString(config[field.key]);
    const display = value || "#0f172a";
    return (
      <div className="zc-field zc-field-color">
        <span>{field.label}</span>
        <div className="zc-field-actions">
          <input
            type="color"
            className="zc-color-swatch"
            value={/^#[0-9a-fA-F]{6}$/.test(value) ? value : display}
            onChange={(e) =>
              onPatch({ ...config, [field.key]: e.target.value })
            }
            aria-label={field.label}
          />
          <input
            className="zc-color-text"
            value={value}
            placeholder="varsayılan"
            onChange={(e) =>
              onPatch({ ...config, [field.key]: e.target.value })
            }
          />
          <button
            type="button"
            className="zc-chip"
            onClick={() => onPatch({ ...config, [field.key]: "" })}
          >
            {field.resetLabel ?? "Sıfırla"}
          </button>
        </div>
        {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
      </div>
    );
  });
  propertyControls.register("number", ({ field, config, onPatch }) => (
    <label className="zc-field">
      <span>{field.label}</span>
      <input
        type="number"
        value={asNumber(config[field.key])}
        onChange={(e) =>
          onPatch({ ...config, [field.key]: Number(e.target.value) })
        }
      />
      {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
    </label>
  ));
  propertyControls.register("relation", (props) => <RelationControl {...props} />);
  propertyControls.register("related", (props) => <RelatedControl {...props} />);
  propertyControls.register("list", listControl);
}

function selectControl({ field, config, onPatch }: PropertyControlProps) {
  const options = field.options ?? [];
  return (
    <label className="zc-field">
      <span>{field.label}</span>
      <select
        value={asString(config[field.key])}
        onChange={(e) => onPatch({ ...config, [field.key]: e.target.value })}
      >
        {options.map((opt) => (
          <option key={opt.value || "__empty"} value={opt.value}>
            {opt.label}
          </option>
        ))}
      </select>
      {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
    </label>
  );
}

/** unused Config type keep for clarity */
export type { Config };
