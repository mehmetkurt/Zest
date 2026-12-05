import { useEffect, useMemo, useState } from "react";
import { useCanvasStore } from "../store/canvasStore";
import { listWidgetOptions, widgetRegistry } from "../widgets/registry";
import type { MediaAssetDto } from "../lib/mediaApi";
import { MediaPicker } from "./MediaPicker";
import { WidgetFieldControl } from "./WidgetFieldControl";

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

/** Sağ ayar çekmecesi — şema-driven alanlar (align/boolean/color/select/icon); media picker. */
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

  const fieldGroups = useMemo(() => {
    const fields = definition?.fields ?? [];
    const groups: { title: string | null; fields: typeof fields }[] = [];
    for (const field of fields) {
      const title = field.group?.trim() || null;
      const last = groups[groups.length - 1];
      if (last && last.title === title) {
        last.fields.push(field);
      } else {
        groups.push({ title, fields: [field] });
      }
    }
    return groups;
  }, [definition]);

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

            {fieldGroups.map((group, index) => (
              <section
                key={`${group.title ?? "default"}-${index}`}
                className="zc-field-group"
              >
                {group.title ? (
                  <h3 className="zc-field-group-title">{group.title}</h3>
                ) : null}
                {group.fields.map((field) => (
                  <WidgetFieldControl
                    key={field.key}
                    field={field}
                    config={config}
                    onPatch={patchConfig}
                    onOpenMedia={() => setPickerOpen(true)}
                  />
                ))}
              </section>
            ))}

            {!definition ? (
              <p className="zc-muted">
                Bilinmeyen widget tipi — registry’de yok: {widget.type}
              </p>
            ) : null}

            <p className="zc-hint">
              Save ≠ Publish — yerel draft + PreviewHub. Medya: Admin{" "}
              <code>/admin/api/media</code>. Marketplace field builder yok.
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
