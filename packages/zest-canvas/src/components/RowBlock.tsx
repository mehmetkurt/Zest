import type { CanvasRow } from "../types/canvas";
import { CellBoard } from "./CellBoard";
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
  return (
    <section
      className={`zc-row zc-chrome-host${selected ? " is-selected" : ""}`}
      onClick={(e) => {
        e.stopPropagation();
        onSelectRow();
      }}
    >
      <ChromeBar kind="row" label="Satır" selected={selected}>
        <button
          type="button"
          className="zc-icon-btn"
          aria-label="Satır sil"
          onClick={(e) => {
            e.stopPropagation();
            onRemoveRow();
          }}
        >
          ×
        </button>
      </ChromeBar>
      <div className="zc-row-grid">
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
