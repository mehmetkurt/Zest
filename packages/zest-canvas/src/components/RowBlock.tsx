import type { CanvasRow } from "../types/canvas";
import { rowChromeStyle, rowGridStyle } from "../lib/structureStyle";
import { useCanvasStore } from "../store/canvasStore";
import { CellBoard } from "./CellBoard";
import { ChromeActions } from "./ChromeActions";
import { ChromeBar } from "./ChromeBar";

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
  const select = useCanvasStore((s) => s.select);
  const hidden = row.visibility === "hidden";
  const pad = row.padding?.trim() || "md";

  return (
    <section
      className={`zc-row zc-chrome-host${selected ? " is-selected" : ""}${hidden ? " is-hidden-row" : ""}`}
      data-row-id={row.id}
      data-row-padding={pad}
      data-row-gap={row.gap ?? "md"}
      data-row-align={row.align ?? "left"}
      data-row-visibility={row.visibility ?? "visible"}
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
      <div className="zc-row-grid" style={rowGridStyle(row)}>
        {row.cells.map((cell) => (
          <CellBoard
            key={cell.id}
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
        ))}
      </div>
    </section>
  );
}
