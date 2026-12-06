import { useMemo, useState } from "react";
import type { WidgetField } from "../widgets/types";
import {
  collectItemKeys,
  createEmptyItem,
  isBooleanishKey,
  isMultilineKey,
  moveItem,
  parseListValue,
  serializeListValue,
  shouldStoreListAsString,
  type ListRepeaterItem,
} from "../lib/listRepeater";

type Config = Record<string, unknown>;

export type ListRepeaterControlProps = {
  field: WidgetField;
  config: Config;
  onPatch: (next: Config) => void;
};

/** A6 — List/repeater property editor (JSON textarea yerine). */
export function ListRepeaterControl({
  field,
  config,
  onPatch,
}: ListRepeaterControlProps) {
  const key = field.key;
  const parsed = useMemo(
    () => parseListValue(config[key]),
    [config, key],
  );
  const [showRaw, setShowRaw] = useState(false);
  const asString = shouldStoreListAsString(key, parsed);
  const keys = collectItemKeys(parsed.items);

  const commit = (items: ListRepeaterItem[]) => {
    onPatch({
      ...config,
      [key]: serializeListValue(items, asString),
    });
  };

  const updateCell = (
    index: number,
    cellKey: string,
    value: string | boolean,
  ) => {
    const items = parsed.items.map((item, i) =>
      i === index ? { ...item, [cellKey]: value } : item,
    );
    commit(items);
  };

  if (parsed.invalid && !showRaw) {
    return (
      <div className="zc-field zc-list-repeater">
        <span>{field.label}</span>
        <p className="zc-hydrate-error" role="status">
          Liste JSON’u okunamadı. Ham metni düzeltin veya sıfırlayın.
        </p>
        <div className="zc-field-actions">
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            onClick={() => setShowRaw(true)}
          >
            Ham JSON
          </button>
          <button
            type="button"
            className="zc-chip"
            onClick={() => commit([])}
          >
            Boş liste
          </button>
        </div>
      </div>
    );
  }

  if (showRaw || parsed.invalid) {
    return (
      <div className="zc-field zc-list-repeater">
        <span>{field.label}</span>
        <textarea
          rows={6}
          value={parsed.rawText}
          onChange={(e) => {
            const v = e.target.value;
            try {
              const next = JSON.parse(v) as unknown;
              if (Array.isArray(next)) {
                onPatch({
                  ...config,
                  [key]: asString ? JSON.stringify(next, null, 2) : next,
                });
                setShowRaw(false);
                return;
              }
            } catch {
              /* keep typing */
            }
            onPatch({ ...config, [key]: v });
          }}
        />
        <div className="zc-field-actions">
          <button
            type="button"
            className="zc-chip"
            onClick={() => setShowRaw(false)}
            disabled={parsed.invalid}
          >
            Editöre dön
          </button>
        </div>
        <span className="zc-field-hint">
          {field.hint ?? "JSON dizi — geçersizse editör kilitlenir"}
        </span>
      </div>
    );
  }

  return (
    <div className="zc-field zc-list-repeater">
      <div className="zc-list-repeater-head">
        <span>{field.label}</span>
        <span className="zc-muted">{parsed.items.length} öğe</span>
      </div>

      {parsed.items.length === 0 ? (
        <p className="zc-muted">Liste boş. Öğe ekleyin.</p>
      ) : null}

      <ul className="zc-list-repeater-list">
        {parsed.items.map((item, index) => {
          const itemKeys =
            keys.length > 0 ? keys : Object.keys(item);
          const titleKey = itemKeys[0];
          const title =
            titleKey != null ? String(item[titleKey] ?? "") : `Öğe ${index + 1}`;
          return (
            <li key={`${key}-${index}`} className="zc-list-repeater-item">
              <header className="zc-list-repeater-item-head">
                <strong className="zc-list-repeater-item-title">
                  {index + 1}. {title || "—"}
                </strong>
                <div className="zc-field-actions">
                  <button
                    type="button"
                    className="zc-chip"
                    disabled={index === 0}
                    aria-label="Yukarı"
                    onClick={() => commit(moveItem(parsed.items, index, index - 1))}
                  >
                    ↑
                  </button>
                  <button
                    type="button"
                    className="zc-chip"
                    disabled={index >= parsed.items.length - 1}
                    aria-label="Aşağı"
                    onClick={() => commit(moveItem(parsed.items, index, index + 1))}
                  >
                    ↓
                  </button>
                  <button
                    type="button"
                    className="zc-chip"
                    aria-label="Sil"
                    onClick={() =>
                      commit(parsed.items.filter((_, i) => i !== index))
                    }
                  >
                    Sil
                  </button>
                </div>
              </header>
              <div className="zc-list-repeater-fields">
                {itemKeys.map((cellKey) => {
                  const sample = item[cellKey];
                  if (isBooleanishKey(cellKey, sample)) {
                    const checked =
                      typeof sample === "boolean"
                        ? sample
                        : String(sample).toLowerCase() === "true";
                    return (
                      <label key={cellKey} className="zc-field zc-field-toggle">
                        <span className="zc-field-toggle-row">
                          <input
                            type="checkbox"
                            checked={checked}
                            onChange={(e) =>
                              updateCell(index, cellKey, e.target.checked)
                            }
                          />
                          <span>{cellKey}</span>
                        </span>
                      </label>
                    );
                  }
                  if (isMultilineKey(cellKey)) {
                    return (
                      <label key={cellKey} className="zc-field">
                        <span>{cellKey}</span>
                        <textarea
                          rows={3}
                          value={sample == null ? "" : String(sample)}
                          onChange={(e) =>
                            updateCell(index, cellKey, e.target.value)
                          }
                        />
                      </label>
                    );
                  }
                  return (
                    <label key={cellKey} className="zc-field">
                      <span>{cellKey}</span>
                      <input
                        value={sample == null ? "" : String(sample)}
                        onChange={(e) =>
                          updateCell(index, cellKey, e.target.value)
                        }
                      />
                    </label>
                  );
                })}
              </div>
            </li>
          );
        })}
      </ul>

      <div className="zc-field-actions">
        <button
          type="button"
          className="zc-btn zc-btn-secondary"
          onClick={() =>
            commit([...parsed.items, createEmptyItem(keys)])
          }
        >
          Öğe ekle
        </button>
        <button
          type="button"
          className="zc-chip"
          onClick={() => setShowRaw(true)}
        >
          Ham JSON
        </button>
      </div>
      <span className="zc-field-hint">
        {field.hint ??
          "Tekrarlayan öğeler — ekle / sırala / sil (model builder yok)"}
      </span>
    </div>
  );
}
