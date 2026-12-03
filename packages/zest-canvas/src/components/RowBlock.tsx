import type { CanvasRow } from "../types/canvas";
import type { WidgetType } from "../types/canvas";
import { CellBoard } from "./CellBoard";

interface RowBlockProps {
  row: CanvasRow;
  selected: boolean;
  selectedWidgetId: string | null;
  selectedCellId: string | null;
  onSelectRow: () => void;
  onRemoveRow: () => void;
  onSelectCell: (cellId: string) => void;
  onSelectWidget: (cellId: string, widgetId: string) => void;
  onAddWidget: (cellId: string, type: WidgetType) => void;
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
  onAddWidget,
  onRemoveWidget,
}: RowBlockProps) {
  return (
    <section
      className={`zc-row${selected ? " is-selected" : ""}`}
      onClick={(e) => {
        e.stopPropagation();
        onSelectRow();
      }}
    >
      <header className="zc-row-head">
        <span className="zc-row-label">Satır</span>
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
      </header>
      <div className="zc-row-grid">
        {row.cells.map((cell) => (
          <CellBoard
            key={cell.id}
            rowId={row.id}
            cell={cell}
            selectedWidgetId={
              selectedCellId === cell.id ? selectedWidgetId : null
            }
            onSelectWidget={(widgetId) => onSelectWidget(cell.id, widgetId)}
            onSelectCell={() => onSelectCell(cell.id)}
            onAddWidget={(type) => onAddWidget(cell.id, type)}
            onRemoveWidget={(widgetId) => onRemoveWidget(cell.id, widgetId)}
          />
        ))}
      </div>
    </section>
  );
}
