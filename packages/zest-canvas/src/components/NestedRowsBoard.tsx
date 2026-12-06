import { useRef } from "react";
import { rowGridStyle } from "../lib/structureStyle";
import { useCanvasStore } from "../store/canvasStore";
import type { CanvasWidget } from "../types/canvas";
import { listWidgetOptions, widgetRegistry } from "../widgets/registry";
import { ChromeActions } from "./ChromeActions";
import { ChromeBar } from "./ChromeBar";
import { ColumnPresetsBar } from "./ColumnPresetsBar";
import { ColumnResizeHandle } from "./ColumnResizeHandle";

export type NestedRowsBoardProps = {
  hostRowId: string;
  hostCellId: string;
  hostWidget: CanvasWidget;
};

/**
 * NestedRows polish — host altında iç satır grid, oran presets, resize handle.
 * Tam DnD yok; ekle / seç / sil / sütun oranı.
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
  const addCellToRow = useCanvasStore((s) => s.addCellToRow);
  const removeCellFromRow = useCanvasStore((s) => s.removeCellFromRow);
  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const activeArea = useCanvasStore((s) => s.activeArea);
  const gridRefs = useRef<Map<string, HTMLDivElement | null>>(new Map());

  const nestableTypes = listWidgetOptions(activeArea).filter((opt) => {
    const def = widgetRegistry.get(opt.type);
    if (!def) return false;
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
      data-nested-count={nested.length}
      onClick={(e) => e.stopPropagation()}
    >
      <header className="zc-nested-head">
        <div className="zc-nested-head-text">
          <span className="zc-nested-title">İç düzen</span>
          <span className="zc-muted zc-nested-sub">
            Satır · sütun · widget (NestedRows)
          </span>
        </div>
        <button
          type="button"
          className="zc-chip"
          onClick={() => addNestedRow(hostRowId, hostCellId, hostWidget.id)}
        >
          İç satır ekle
        </button>
      </header>

      {nested.length === 0 ? (
        <div className="zc-nested-empty-card">
          <p className="zc-muted zc-nested-empty">
            Bu widget altında iç satır yok. Sütunlu içerik için iç satır ekleyin;
            oranlar ve sürükle-genişlet kök satırlarla aynı.
          </p>
          <button
            type="button"
            className="zc-chip"
            onClick={() => addNestedRow(hostRowId, hostCellId, hostWidget.id)}
          >
            İlk iç satırı ekle
          </button>
        </div>
      ) : null}

      <ul className="zc-nested-list">
        {nested.map((row, ri) => {
          const rowSelected =
            selection?.kind === "row" && selection.rowId === row.id;
          return (
            <li
              key={row.id}
              className={`zc-nested-row zc-chrome-host${rowSelected ? " is-selected" : ""}`}
              data-nested-row={row.id}
              data-cell-count={row.cells.length}
            >
              <ChromeBar
                kind="row"
                label={`İç satır ${ri + 1}`}
                selected={rowSelected}
              >
                <button
                  type="button"
                  className="zc-chip zc-chip-quiet"
                  onClick={() => select({ kind: "row", rowId: row.id })}
                >
                  Seç
                </button>
                <ChromeActions
                  onDuplicate={() => {
                    select({ kind: "row", rowId: row.id });
                    duplicateStructure();
                  }}
                  onDelete={() => removeNestedRow(row.id)}
                  deleteLabel="İç satırı sil"
                />
              </ChromeBar>

              <div className="zc-row-layout-tools zc-nested-tools">
                <ColumnPresetsBar rowId={row.id} cells={row.cells} compact />
                {row.cells.length < 4 ? (
                  <button
                    type="button"
                    className="zc-chip zc-chip-quiet"
                    title="Sütun ekle"
                    onClick={() => addCellToRow(row.id)}
                  >
                    + Sütun
                  </button>
                ) : null}
              </div>

              <div
                ref={(el) => {
                  gridRefs.current.set(row.id, el);
                }}
                className="zc-row-grid zc-nested-grid"
                style={rowGridStyle(row)}
              >
                {row.cells.map((cell, ci) => {
                  const cellSelected =
                    selection?.kind === "cell" &&
                    selection.rowId === row.id &&
                    selection.cellId === cell.id;
                  const span = cell.span > 0 ? cell.span : 12;
                  return (
                    <div
                      key={cell.id}
                      className="zc-cell-slot"
                      data-span={span}
                    >
                      <div
                        className={`zc-nested-cell zc-chrome-host${cellSelected ? " is-selected" : ""}`}
                        data-span={span}
                        style={{ ["--zest-span" as string]: span }}
                        onClick={() =>
                          select({
                            kind: "cell",
                            rowId: row.id,
                            cellId: cell.id,
                          })
                        }
                      >
                        <ChromeBar
                          kind="cell"
                          label={`Hücre ${ci + 1} · span ${span}`}
                          selected={cellSelected}
                        >
                          {cell.widgets.length === 0 &&
                          row.cells.length > 1 ? (
                            <button
                              type="button"
                              className="zc-icon-btn"
                              aria-label="Boş hücreyi sil"
                              title="Boş hücreyi sil"
                              onClick={(e) => {
                                e.stopPropagation();
                                removeCellFromRow(row.id, cell.id);
                              }}
                            >
                              ×
                            </button>
                          ) : null}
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
                                  onClick={(e) => {
                                    e.stopPropagation();
                                    select({
                                      kind: "widget",
                                      rowId: row.id,
                                      cellId: cell.id,
                                      widgetId: w.id,
                                    });
                                  }}
                                >
                                  <span>
                                    {widgetRegistry.labelFor(w.type)}
                                  </span>
                                  <span className="zc-muted">{w.type}</span>
                                </button>
                                <button
                                  type="button"
                                  className="zc-icon-btn"
                                  aria-label="Widget sil"
                                  onClick={(e) => {
                                    e.stopPropagation();
                                    removeWidget(row.id, cell.id, w.id);
                                  }}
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
                                onClick={(e) => e.stopPropagation()}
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
                            Bu host altına düşebilen widget yok
                            (allowedParents).
                          </p>
                        )}
                      </div>

                      {ci < row.cells.length - 1 ? (
                        <ColumnResizeHandle
                          rowId={row.id}
                          leftCell={cell}
                          rightCell={row.cells[ci + 1]!}
                          getRowWidth={() =>
                            gridRefs.current.get(row.id)?.clientWidth ?? 0
                          }
                        />
                      ) : null}
                    </div>
                  );
                })}
              </div>
            </li>
          );
        })}
      </ul>
    </div>
  );
}
