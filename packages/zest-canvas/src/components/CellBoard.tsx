import {
  SortableContext,
  verticalListSortingStrategy,
} from "@dnd-kit/sortable";
import { useDroppable } from "@dnd-kit/core";
import type { CanvasCell } from "../types/canvas";
import { cellChromeStyle } from "../lib/structureStyle";
import { useCanvasStore } from "../store/canvasStore";
import { ChromeActions } from "./ChromeActions";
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

  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const select = useCanvasStore((s) => s.select);
  const span = cell.span > 0 ? cell.span : 12;
  const align = cell.align?.trim() || "left";
  const cellStyle = {
    ["--zest-span" as string]: span,
    ...cellChromeStyle(cell),
  };

  return (
    <div
      className={`zc-cell zc-chrome-host${selected ? " is-selected" : ""}${isOver ? " is-over" : ""}`}
      style={cellStyle}
      data-span={span}
      data-cell-align={align}
      data-dropzone="cell"
      data-drop-active={isOver ? "1" : "0"}
      onClick={(e) => {
        e.stopPropagation();
        onSelectCell();
      }}
    >
      <ChromeBar
        kind="cell"
        label={`Hücre · span ${span}`}
        selected={selected}
      >
        <ChromeActions
          onDuplicate={() => {
            select({ kind: "cell", rowId, cellId: cell.id });
            duplicateStructure();
          }}
        />
      </ChromeBar>
      <div
        ref={setNodeRef}
        className={`zc-cell-drop${isOver ? " is-drop-target" : ""}${cell.widgets.length === 0 ? " is-empty" : ""}`}
      >
        {isOver ? (
          <div className="zc-drop-indicator" aria-hidden>
            <span>Bırak — buraya eklenecek</span>
          </div>
        ) : null}
        <SortableContext
          items={cell.widgets.map((w) => w.id)}
          strategy={verticalListSortingStrategy}
        >
          {cell.widgets.length === 0 ? (
            <p className="zc-empty zc-dropzone-empty">
              {isOver
                ? "Bırak — widget eklenecek"
                : "Paletten widget veya yapı bloğu sürükleyin"}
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
