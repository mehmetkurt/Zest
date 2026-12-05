import {
  SortableContext,
  verticalListSortingStrategy,
} from "@dnd-kit/sortable";
import { useDroppable } from "@dnd-kit/core";
import type { CanvasCell } from "../types/canvas";
import { ChromeBar } from "./ChromeBar";
import { WidgetCard } from "./WidgetCard";

interface CellBoardProps {
  rowId: string;
  cell: CanvasCell;
  selected: boolean;
  selectedWidgetId: string | null;
  onSelectWidget: (widgetId: string) => void;
  onSelectCell: () => void;
  onRemoveWidget: (widgetId: string) => void;
}

export function CellBoard({
  rowId,
  cell,
  selected,
  selectedWidgetId,
  onSelectWidget,
  onSelectCell,
  onRemoveWidget,
}: CellBoardProps) {
  const { setNodeRef, isOver } = useDroppable({
    id: `cell:${rowId}:${cell.id}`,
    data: { rowId, cellId: cell.id, accepts: ["widget", "palette"] },
  });

  return (
    <div
      className={`zc-cell zc-chrome-host${selected ? " is-selected" : ""}${isOver ? " is-over" : ""}`}
      onClick={(e) => {
        e.stopPropagation();
        onSelectCell();
      }}
    >
      <ChromeBar
        kind="cell"
        label={`Hücre · span ${cell.span}`}
        selected={selected}
      />
      <div ref={setNodeRef} className="zc-cell-drop">
        <SortableContext
          items={cell.widgets.map((w) => w.id)}
          strategy={verticalListSortingStrategy}
        >
          {cell.widgets.length === 0 ? (
            <p className="zc-empty">
              {isOver
                ? "Bırak — widget eklenecek"
                : "Paletten widget sürükleyin"}
            </p>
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
    </div>
  );
}
