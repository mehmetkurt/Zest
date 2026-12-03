import { useEffect, useState } from "react";
import { useCanvasStore } from "../store/canvasStore";
import { listWidgetOptions, widgetRegistry } from "../widgets/registry";
import type { MediaAssetDto } from "../lib/mediaApi";
import { MediaPicker } from "./MediaPicker";

function parseConfig(configJson?: string | null): Record<string, unknown> {
  if (!configJson) return {};
  try {
    const value = JSON.parse(configJson) as unknown;
    return value && typeof value === "object"
      ? (value as Record<string, unknown>)
      : {};
  } catch {
    return {};
  }
}

/** Sağ ayar çekmecesi — seçili widget özellikleri; media picker korunur. */
export function SettingsDrawer() {
  const selection = useCanvasStore((s) => s.selection);
  const updateWidget = useCanvasStore((s) => s.updateWidget);
  const select = useCanvasStore((s) => s.select);
  const rows = useCanvasStore((s) => s.rows);
  const [pickerOpen, setPickerOpen] = useState(false);
  const open = selection?.kind === "widget";

  useEffect(() => {
    if (!open) setPickerOpen(false);
  }, [open]);

  const widget =
    selection?.kind === "widget"
      ? rows
          .find((r) => r.id === selection.rowId)
          ?.cells.find((c) => c.id === selection.cellId)
          ?.widgets.find((w) => w.id === selection.widgetId)
      : undefined;

  const definition = widget ? widgetRegistry.get(widget.type) : undefined;
  const config = widget ? parseConfig(widget.configJson) : {};
  const options = listWidgetOptions();

  const patchConfig = (next: Record<string, unknown>) => {
    if (selection?.kind !== "widget") return;
    updateWidget(selection.rowId, selection.cellId, selection.widgetId, {
      configJson: JSON.stringify(next),
    });
  };

  const onMediaSelect = (asset: MediaAssetDto) => {
    patchConfig({
      ...config,
      mediaId: asset.id,
      src: asset.contentUrl,
      alt: asset.altText || asset.fileName || String(config.alt ?? ""),
    });
  };

  return (
    <aside
      className={`zc-drawer${open ? " is-open" : ""}`}
      aria-label="Widget ayarları"
      aria-hidden={!open}
    >
      <div className="zc-drawer-panel">
        <header className="zc-drawer-head">
          <h2 className="zc-drawer-title">Ayarlar</h2>
          <button
            type="button"
            className="zc-icon-btn"
            aria-label="Çekmeceyi kapat"
            disabled={!open}
            onClick={() => select(null)}
          >
            ×
          </button>
        </header>

        {!open || !widget || selection?.kind !== "widget" ? (
          <p className="zc-muted zc-drawer-empty">
            Düzenlemek için bir widget seçin veya paletten sürükleyin.
          </p>
        ) : (
          <div className="zc-drawer-body">
            <label className="zc-field">
              <span>Tür</span>
              <select
                value={widget.type}
                onChange={(e) => {
                  const type = e.target.value;
                  updateWidget(
                    selection.rowId,
                    selection.cellId,
                    selection.widgetId,
                    {
                      type,
                      configJson: widgetRegistry.defaultConfigJson(type),
                    },
                  );
                }}
              >
                {options.map((w) => (
                  <option key={w.type} value={w.type}>
                    {w.label}
                  </option>
                ))}
              </select>
            </label>

            {definition?.fields.map((field) => {
              if (field.kind === "media") {
                const src = String(config.src ?? "");
                const mediaId = String(config.mediaId ?? "");
                return (
                  <div key={field.key} className="zc-field">
                    <span>{field.label}</span>
                    {src ? (
                      <div className="zc-media-preview">
                        <img src={src} alt={String(config.alt ?? "")} />
                      </div>
                    ) : null}
                    <p className="zc-media-meta-line">
                      {mediaId
                        ? `Seçili: ${mediaId.slice(0, 8)}…`
                        : "Medya seçilmedi"}
                    </p>
                    <div className="zc-field-actions">
                      <button
                        type="button"
                        className="zc-btn zc-btn-secondary"
                        onClick={() => setPickerOpen(true)}
                      >
                        Medyadan seç
                      </button>
                      {src ? (
                        <button
                          type="button"
                          className="zc-chip"
                          onClick={() =>
                            patchConfig({
                              ...config,
                              src: "",
                              mediaId: "",
                            })
                          }
                        >
                          Temizle
                        </button>
                      ) : null}
                    </div>
                  </div>
                );
              }

              const value = String(config[field.key] ?? "");
              if (field.kind === "textarea") {
                return (
                  <label key={field.key} className="zc-field">
                    <span>{field.label}</span>
                    <textarea
                      rows={4}
                      value={value}
                      onChange={(e) =>
                        patchConfig({ ...config, [field.key]: e.target.value })
                      }
                    />
                  </label>
                );
              }

              return (
                <label key={field.key} className="zc-field">
                  <span>{field.label}</span>
                  <input
                    value={value}
                    onChange={(e) =>
                      patchConfig({ ...config, [field.key]: e.target.value })
                    }
                  />
                </label>
              );
            })}

            {!definition ? (
              <p className="zc-muted">
                Bilinmeyen widget tipi — registry’de yok: {widget.type}
              </p>
            ) : null}

            <p className="zc-hint">
              Save ≠ Publish — yerel draft + PreviewHub. Medya: Admin{" "}
              <code>/admin/api/media</code>.
            </p>

            <MediaPicker
              open={pickerOpen}
              onClose={() => setPickerOpen(false)}
              onSelect={onMediaSelect}
            />
          </div>
        )}
      </div>
    </aside>
  );
}
