import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import type { CSSProperties } from "react";
import type { CanvasWidget } from "../types/canvas";
import { useCanvasStore } from "../store/canvasStore";
import { widgetRegistry } from "../widgets/registry";
import { ChromeActions } from "./ChromeActions";
import { ChromeBar } from "./ChromeBar";
import { NestedRowsBoard } from "./NestedRowsBoard";
import { supportsInlineEdit } from "../lib/inlineEditFields";
import { WidgetLivePreview } from "./WidgetLivePreview";

function supportsInlineHint(type: string): "1" | "0" {
  return supportsInlineEdit(type) ? "1" : "0";
}

interface WidgetCardProps {
  widget: CanvasWidget;
  rowId: string;
  cellId: string;
  selected: boolean;
  onSelect: () => void;
  onRemove: () => void;
}

export function WidgetCard({
  widget,
  rowId,
  cellId,
  selected,
  onSelect,
  onRemove,
}: WidgetCardProps) {
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: widget.id });

  const style: CSSProperties = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.55 : 1,
  };

  const label = widgetRegistry.labelFor(widget.type);
  const moveWidgetById = useCanvasStore((s) => s.moveWidgetById);
  const canMoveWidgetById = useCanvasStore((s) => s.canMoveWidgetById);
  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const select = useCanvasStore((s) => s.select);

  return (
    <article
      ref={setNodeRef}
      style={style}
      className={`zc-widget zc-chrome-host zc-widget--live${selected ? " is-selected" : ""}`}
      data-widget-type={widget.type}
      onClick={(e) => {
        e.stopPropagation();
        onSelect();
      }}
    >
      <ChromeBar kind="widget" label={label} selected={selected}>
        <button
          type="button"
          className="zc-drag"
          aria-label="Sürükle"
          {...attributes}
          {...listeners}
        >
          ⋮⋮
        </button>
        <ChromeActions
          canMoveUp={canMoveWidgetById(widget.id, -1)}
          canMoveDown={canMoveWidgetById(widget.id, 1)}
          onMoveUp={() => moveWidgetById(widget.id, -1)}
          onMoveDown={() => moveWidgetById(widget.id, 1)}
          onDuplicate={() => {
            select({
              kind: "widget",
              rowId,
              cellId,
              widgetId: widget.id,
            });
            duplicateStructure();
          }}
          onDelete={onRemove}
          deleteLabel="Widget sil"
        />
      </ChromeBar>
      <div className="zc-widget-live" data-supports-inline={supportsInlineHint(widget.type)}>
        <WidgetLivePreview
          widget={widget}
          rowId={rowId}
          cellId={cellId}
          selected={selected}
        />
      </div>
      {selected || (widget.nestedRows?.length ?? 0) > 0 ? (
        <NestedRowsBoard
          hostRowId={rowId}
          hostCellId={cellId}
          hostWidget={widget}
        />
      ) : null}
    </article>
  );
}
