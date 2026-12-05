import type { WidgetField } from "../widgets/types";
import { ALIGN_OPTIONS } from "../widgets/types";

type Config = Record<string, unknown>;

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

/** Şema-driven tek alan kontrolü — SettingsDrawer. */
export function WidgetFieldControl(props: {
  field: WidgetField;
  config: Config;
  onPatch: (next: Config) => void;
  onOpenMedia?: () => void;
}) {
  const { field, config, onPatch, onOpenMedia } = props;
  const key = field.key;

  if (field.kind === "media") {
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

  if (field.kind === "textarea") {
    return (
      <label className="zc-field">
        <span>{field.label}</span>
        <textarea
          rows={4}
          value={asString(config[key])}
          onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
        />
      </label>
    );
  }

  if (field.kind === "boolean") {
    const checked = asBool(config[key]);
    return (
      <label className="zc-field zc-field-toggle">
        <span className="zc-field-toggle-row">
          <input
            type="checkbox"
            checked={checked}
            onChange={(e) => onPatch({ ...config, [key]: e.target.checked })}
          />
          <span>{field.label}</span>
        </span>
        {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
      </label>
    );
  }

  if (field.kind === "align") {
    const options = field.options?.length ? field.options : ALIGN_OPTIONS;
    const value = asString(config[key], "left");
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
              onClick={() => onPatch({ ...config, [key]: opt.value })}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </fieldset>
    );
  }

  if (field.kind === "select" || field.kind === "icon") {
    const options = field.options ?? [];
    return (
      <label className="zc-field">
        <span>{field.label}</span>
        <select
          value={asString(config[key])}
          onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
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

  if (field.kind === "color") {
    const value = asString(config[key]);
    const display = value || "#0f172a";
    return (
      <div className="zc-field zc-field-color">
        <span>{field.label}</span>
        <div className="zc-field-actions">
          <input
            type="color"
            className="zc-color-swatch"
            value={/^#[0-9a-fA-F]{6}$/.test(value) ? value : display}
            onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
            aria-label={field.label}
          />
          <input
            className="zc-color-text"
            value={value}
            placeholder="varsayılan"
            onChange={(e) => onPatch({ ...config, [key]: e.target.value })}
          />
          <button
            type="button"
            className="zc-chip"
            onClick={() => onPatch({ ...config, [key]: "" })}
          >
            {field.resetLabel ?? "Sıfırla"}
          </button>
        </div>
        {field.hint ? <span className="zc-field-hint">{field.hint}</span> : null}
      </div>
    );
  }

  // text (default)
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
