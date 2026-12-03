import {
  SortableContext,
  verticalListSortingStrategy,
} from "@dnd-kit/sortable";
import { useDroppable } from "@dnd-kit/core";
import type { CanvasCell, WidgetType } from "../types/canvas";
import { listWidgetOptions } from "../widgets/registry";
import { WidgetCard } from "./WidgetCard";

interface CellBoardProps {
  rowId: string;
  cell: CanvasCell;
  selectedWidgetId: string | null;
  onSelectWidget: (widgetId: string) => void;
  onSelectCell: () => void;
  onAddWidget: (type: WidgetType) => void;
  onRemoveWidget: (widgetId: string) => void;
}

export function CellBoard({
  rowId,
  cell,
  selectedWidgetId,
  onSelectWidget,
  onSelectCell,
  onAddWidget,
  onRemoveWidget,
}: CellBoardProps) {
  const { setNodeRef, isOver } = useDroppable({
    id: `cell:${rowId}:${cell.id}`,
    data: { rowId, cellId: cell.id },
  });

  const options = listWidgetOptions();

  return (
    <div
      className={`zc-cell${isOver ? " is-over" : ""}`}
      onClick={(e) => {
        e.stopPropagation();
        onSelectCell();
      }}
    >
      <div className="zc-cell-meta">Hücre · span {cell.span}</div>
      <div ref={setNodeRef} className="zc-cell-drop">
        <SortableContext
          items={cell.widgets.map((w) => w.id)}
          strategy={verticalListSortingStrategy}
        >
          {cell.widgets.length === 0 ? (
            <p className="zc-empty">Widget sürükle veya ekle</p>
          ) : (
            cell.widgets.map((widget) => (
              <WidgetCard
                key={widget.id}
                widget={widget}
                rowId={rowId}
                cellId={cell.id}
                selected={selectedWidgetId === widget.id}
                onSelect={() => onSelectWidget(widget.id)}
                onRemove={() => onRemoveWidget(widget.id)}
              />
            ))
          )}
        </SortableContext>
      </div>
      <div className="zc-cell-actions">
        {options.map((w) => (
          <button
            key={w.type}
            type="button"
            className="zc-chip"
            onClick={(e) => {
              e.stopPropagation();
              onAddWidget(w.type);
            }}
          >
            + {w.label}
          </button>
        ))}
      </div>
    </div>
  );
}
