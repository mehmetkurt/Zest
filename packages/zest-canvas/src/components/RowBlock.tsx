import { useRef } from "react";
import type { CanvasRow } from "../types/canvas";
import { rowChromeStyle, rowGridStyle } from "../lib/structureStyle";
import { useCanvasStore } from "../store/canvasStore";
import { CellBoard } from "./CellBoard";
import { ChromeActions } from "./ChromeActions";
import { ChromeBar } from "./ChromeBar";
import { ColumnPresetsBar } from "./ColumnPresetsBar";
import { ColumnResizeHandle } from "./ColumnResizeHandle";

interface RowBlockProps {
  row: CanvasRow;
  selected: boolean;
  selectedWidgetId: string | null;
  selectedCellId: string | null;
  onSelectRow: () => void;
  onRemoveRow: () => void;
  onSelectCell: (cellId: string) => void;
  onSelectWidget: (cellId: string, widgetId: string) => void;
  onRemoveWidget: (cellId: string, widgetId: string) => void;
}

export function RowBlock({
  row,
  selected,
  selectedWidgetId,
  selectedCellId,
  onSelectRow,
  onRemoveRow,
  onSelectCell,
  onSelectWidget,
  onRemoveWidget,
}: RowBlockProps) {
  const moveRow = useCanvasStore((s) => s.moveRow);
  const canMoveRow = useCanvasStore((s) => s.canMoveRow);
  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const addCellToRow = useCanvasStore((s) => s.addCellToRow);
  const select = useCanvasStore((s) => s.select);
  const gridRef = useRef<HTMLDivElement>(null);
  const hidden = row.visibility === "hidden";
  const pad = row.padding?.trim() || "md";
  const multi = row.cells.length > 1;

  return (
    <section
      className={`zc-row zc-chrome-host${selected ? " is-selected" : ""}${hidden ? " is-hidden-row" : ""}`}
      data-row-id={row.id}
      data-row-padding={pad}
      data-row-gap={row.gap ?? "md"}
      data-row-align={row.align ?? "left"}
      data-row-visibility={row.visibility ?? "visible"}
      data-cell-count={row.cells.length}
      style={rowChromeStyle(row)}
      onClick={(e) => {
        e.stopPropagation();
        onSelectRow();
      }}
    >
      <ChromeBar
        kind="row"
        label={hidden ? "Satır · gizli" : "Satır"}
        selected={selected}
      >
        <ChromeActions
          canMoveUp={canMoveRow(row.id, -1)}
          canMoveDown={canMoveRow(row.id, 1)}
          onMoveUp={() => moveRow(row.id, -1)}
          onMoveDown={() => moveRow(row.id, 1)}
          onDuplicate={() => {
            select({ kind: "row", rowId: row.id });
            duplicateStructure();
          }}
          onDelete={onRemoveRow}
          deleteLabel="Satır sil"
        />
      </ChromeBar>

      {selected || multi ? (
        <div className="zc-row-layout-tools">
          <ColumnPresetsBar rowId={row.id} cells={row.cells} compact />
          {row.cells.length < 4 ? (
            <button
              type="button"
              className="zc-chip zc-chip-quiet"
              title="Sütun ekle"
              onClick={(e) => {
                e.stopPropagation();
                addCellToRow(row.id);
              }}
            >
              + Sütun
            </button>
          ) : null}
        </div>
      ) : null}

      <div ref={gridRef} className="zc-row-grid" style={rowGridStyle(row)}>
        {row.cells.map((cell, index) => (
          <div key={cell.id} className="zc-cell-slot" data-span={cell.span}>
            <CellBoard
              rowId={row.id}
              cell={cell}
              selected={selectedCellId === cell.id && !selectedWidgetId}
              selectedWidgetId={
                selectedCellId === cell.id ? selectedWidgetId : null
              }
              onSelectWidget={(widgetId) => onSelectWidget(cell.id, widgetId)}
              onSelectCell={() => onSelectCell(cell.id)}
              onRemoveWidget={(widgetId) => onRemoveWidget(cell.id, widgetId)}
            />
            {index < row.cells.length - 1 ? (
              <ColumnResizeHandle
                rowId={row.id}
                leftCell={cell}
                rightCell={row.cells[index + 1]!}
                getRowWidth={() => gridRef.current?.clientWidth ?? 0}
              />
            ) : null}
          </div>
        ))}
      </div>
    </section>
  );
}
