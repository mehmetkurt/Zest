import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import type { CSSProperties } from "react";
import type { CanvasWidget } from "../types/canvas";
import { WIDGET_TYPES } from "../types/canvas";

interface WidgetCardProps {
  widget: CanvasWidget;
  rowId: string;
  cellId: string;
  selected: boolean;
  onSelect: () => void;
  onRemove: () => void;
}

function labelFor(type: string): string {
  return WIDGET_TYPES.find((w) => w.type === type)?.label ?? type;
}

function previewText(widget: CanvasWidget): string {
  try {
    const cfg = widget.configJson
      ? (JSON.parse(widget.configJson) as { text?: string; alt?: string })
      : {};
    return cfg.text ?? cfg.alt ?? "—";
  } catch {
    return "—";
  }
}

export function WidgetCard({
  widget,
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

  return (
    <article
      ref={setNodeRef}
      style={style}
      className={`zc-widget${selected ? " is-selected" : ""}`}
      onClick={(e) => {
        e.stopPropagation();
        onSelect();
      }}
    >
      <header className="zc-widget-head">
        <button
          type="button"
          className="zc-drag"
          aria-label="Sürükle"
          {...attributes}
          {...listeners}
        >
          ⋮⋮
        </button>
        <span className="zc-widget-type">{labelFor(widget.type)}</span>
        <button
          type="button"
          className="zc-icon-btn"
          aria-label="Widget sil"
          onClick={(e) => {
            e.stopPropagation();
            onRemove();
          }}
        >
          ×
        </button>
      </header>
      <p className="zc-widget-preview">{previewText(widget)}</p>
    </article>
  );
}
