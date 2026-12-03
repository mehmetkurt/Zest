import { useCanvasStore } from "../store/canvasStore";
import { WIDGET_TYPES } from "../types/canvas";
import type { WidgetType } from "../types/canvas";

export function Inspector() {
  const selection = useCanvasStore((s) => s.selection);
  const updateWidget = useCanvasStore((s) => s.updateWidget);
  const rows = useCanvasStore((s) => s.rows);

  if (selection?.kind !== "widget") {
    return (
      <aside className="zc-inspector">
        <h2 className="zc-inspector-title">Özellikler</h2>
        <p className="zc-muted">Düzenlemek için bir widget seçin.</p>
      </aside>
    );
  }

  const row = rows.find((r) => r.id === selection.rowId);
  const cell = row?.cells.find((c) => c.id === selection.cellId);
  const widget = cell?.widgets.find((w) => w.id === selection.widgetId);

  if (!widget) {
    return (
      <aside className="zc-inspector">
        <h2 className="zc-inspector-title">Özellikler</h2>
        <p className="zc-muted">Seçim bulunamadı.</p>
      </aside>
    );
  }

  let text = "";
  let alt = "";
  let src = "";
  try {
    const cfg = widget.configJson
      ? (JSON.parse(widget.configJson) as {
          text?: string;
          alt?: string;
          src?: string;
        })
      : {};
    text = cfg.text ?? "";
    alt = cfg.alt ?? "";
    src = cfg.src ?? "";
  } catch {
    /* ignore */
  }

  const patchConfig = (next: Record<string, string>) => {
    updateWidget(selection.rowId, selection.cellId, selection.widgetId, {
      configJson: JSON.stringify(next),
    });
  };

  return (
    <aside className="zc-inspector">
      <h2 className="zc-inspector-title">Özellikler</h2>
      <label className="zc-field">
        <span>Tür</span>
        <select
          value={widget.type}
          onChange={(e) => {
            const type = e.target.value as WidgetType;
            const defaults: Record<WidgetType, Record<string, string>> = {
              heading: { text: text || "Başlık" },
              text: { text: text || "Metin" },
              image: { alt: alt || "Görsel", src },
            };
            updateWidget(selection.rowId, selection.cellId, selection.widgetId, {
              type,
              configJson: JSON.stringify(defaults[type]),
            });
          }}
        >
          {WIDGET_TYPES.map((w) => (
            <option key={w.type} value={w.type}>
              {w.label}
            </option>
          ))}
        </select>
      </label>

      {(widget.type === "heading" || widget.type === "text") && (
        <label className="zc-field">
          <span>İçerik</span>
          <textarea
            rows={4}
            value={text}
            onChange={(e) => patchConfig({ text: e.target.value })}
          />
        </label>
      )}

      {widget.type === "image" && (
        <>
          <label className="zc-field">
            <span>Alt metin</span>
            <input
              value={alt}
              onChange={(e) => patchConfig({ alt: e.target.value, src })}
            />
          </label>
          <label className="zc-field">
            <span>Kaynak (stub)</span>
            <input
              value={src}
              placeholder="https://…"
              onChange={(e) => patchConfig({ alt, src: e.target.value })}
            />
          </label>
        </>
      )}

      <p className="zc-hint">
        Save ≠ Publish — bu ada yalnızca yerel draft düzenler. Persist / PreviewHub
        sonraki faz.
      </p>
    </aside>
  );
}
