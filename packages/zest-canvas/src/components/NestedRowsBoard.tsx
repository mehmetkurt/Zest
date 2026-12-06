import { useCanvasStore } from "../store/canvasStore";
import type { CanvasWidget } from "../types/canvas";
import { listWidgetOptions, widgetRegistry } from "../widgets/registry";
import { ChromeBar } from "./ChromeBar";

export type NestedRowsBoardProps = {
  hostRowId: string;
  hostCellId: string;
  hostWidget: CanvasWidget;
};

/**
 * NestedRows temel UI — host widget altında iç satır / hücre / widget.
 * Tam DnD yok; ekle / seç / sil.
 */
export function NestedRowsBoard({
  hostRowId,
  hostCellId,
  hostWidget,
}: NestedRowsBoardProps) {
  const nested = hostWidget.nestedRows ?? [];
  const selection = useCanvasStore((s) => s.selection);
  const select = useCanvasStore((s) => s.select);
  const addNestedRow = useCanvasStore((s) => s.addNestedRow);
  const removeNestedRow = useCanvasStore((s) => s.removeNestedRow);
  const addWidget = useCanvasStore((s) => s.addWidget);
  const removeWidget = useCanvasStore((s) => s.removeWidget);
  const activeArea = useCanvasStore((s) => s.activeArea);

  const nestableTypes = listWidgetOptions(activeArea).filter((opt) => {
    const def = widgetRegistry.get(opt.type);
    if (!def) return false;
    // Parent = host widget type (nested drop)
    const parents = def.allowedParents;
    if (parents == null) return true;
    if (parents.length === 0) return false;
    if (parents.some((p) => p === "*")) return true;
    return parents.some(
      (p) => p.trim().toLowerCase() === hostWidget.type.toLowerCase(),
    );
  });

  return (
    <div
      className="zc-nested"
      data-host-widget={hostWidget.id}
      onClick={(e) => e.stopPropagation()}
    >
      <header className="zc-nested-head">
        <span className="zc-nested-title">İç satırlar (NestedRows)</span>
        <button
          type="button"
          className="zc-chip"
          onClick={() =>
            addNestedRow(hostRowId, hostCellId, hostWidget.id)
          }
        >
          İç satır ekle
        </button>
      </header>

      {nested.length === 0 ? (
        <p className="zc-muted zc-nested-empty">
          Bu widget altında satır yok. İçerik blokları eklemek için iç satır
          oluşturun.
        </p>
      ) : null}

      <ul className="zc-nested-list">
        {nested.map((row, ri) => {
          const rowSelected =
            selection?.kind === "row" && selection.rowId === row.id;
          return (
            <li
              key={row.id}
              className={`zc-nested-row zc-chrome-host${rowSelected ? " is-selected" : ""}`}
            >
              <ChromeBar
                kind="row"
                label={`İç satır ${ri + 1}`}
                selected={rowSelected}
              >
                <button
                  type="button"
                  className="zc-chip"
                  onClick={() => select({ kind: "row", rowId: row.id })}
                >
                  Seç
                </button>
                <button
                  type="button"
                  className="zc-icon-btn"
                  aria-label="İç satırı sil"
                  onClick={() => removeNestedRow(row.id)}
                >
                  ×
                </button>
              </ChromeBar>

              {row.cells.map((cell, ci) => {
                const cellSelected =
                  selection?.kind === "cell" &&
                  selection.rowId === row.id &&
                  selection.cellId === cell.id;
                return (
                  <div
                    key={cell.id}
                    className={`zc-nested-cell zc-chrome-host${cellSelected ? " is-selected" : ""}`}
                  >
                    <ChromeBar
                      kind="cell"
                      label={`Hücre ${ci + 1} · span ${cell.span}`}
                      selected={cellSelected}
                    >
                      <button
                        type="button"
                        className="zc-chip"
                        onClick={() =>
                          select({
                            kind: "cell",
                            rowId: row.id,
                            cellId: cell.id,
                          })
                        }
                      >
                        Seç
                      </button>
                    </ChromeBar>

                    <ul className="zc-nested-widgets">
                      {cell.widgets.map((w) => {
                        const wSelected =
                          selection?.kind === "widget" &&
                          selection.widgetId === w.id;
                        return (
                          <li
                            key={w.id}
                            className={`zc-nested-widget${wSelected ? " is-selected" : ""}`}
                          >
                            <button
                              type="button"
                              className="zc-nested-widget-btn"
                              onClick={() =>
                                select({
                                  kind: "widget",
                                  rowId: row.id,
                                  cellId: cell.id,
                                  widgetId: w.id,
                                })
                              }
                            >
                              <span>{widgetRegistry.labelFor(w.type)}</span>
                              <span className="zc-muted">{w.type}</span>
                            </button>
                            <button
                              type="button"
                              className="zc-icon-btn"
                              aria-label="Widget sil"
                              onClick={() =>
                                removeWidget(row.id, cell.id, w.id)
                              }
                            >
                              ×
                            </button>
                          </li>
                        );
                      })}
                    </ul>

                    {nestableTypes.length > 0 ? (
                      <div className="zc-nested-add">
                        <label className="zc-field">
                          <span className="zc-field-hint">Widget ekle</span>
                          <select
                            defaultValue=""
                            onChange={(e) => {
                              const type = e.target.value;
                              e.target.value = "";
                              if (!type) return;
                              addWidget(row.id, cell.id, type);
                            }}
                          >
                            <option value="" disabled>
                              Seçin…
                            </option>
                            {nestableTypes.map((opt) => (
                              <option key={opt.type} value={opt.type}>
                                {opt.label}
                              </option>
                            ))}
                          </select>
                        </label>
                      </div>
                    ) : (
                      <p className="zc-muted">
                        Bu host altına düşebilen widget yok (allowedParents).
                      </p>
                    )}
                  </div>
                );
              })}
            </li>
          );
        })}
      </ul>
    </div>
  );
}
