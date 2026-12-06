import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import type { CSSProperties } from "react";
import type { CanvasWidget } from "../types/canvas";
import { widgetRegistry } from "../widgets/registry";
import { ChromeBar } from "./ChromeBar";
import { NestedRowsBoard } from "./NestedRowsBoard";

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
  const preview = widgetRegistry.previewText(widget.type, widget.configJson);

  let thumbSrc = "";
  if (widget.type === "image") {
    try {
      const cfg = widget.configJson
        ? (JSON.parse(widget.configJson) as { src?: string })
        : {};
      thumbSrc = cfg.src ?? "";
    } catch {
      thumbSrc = "";
    }
  }

  return (
    <article
      ref={setNodeRef}
      style={style}
      className={`zc-widget zc-chrome-host${selected ? " is-selected" : ""}`}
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
      </ChromeBar>
      {thumbSrc ? (
        <div className="zc-widget-thumb">
          <img src={thumbSrc} alt="" />
        </div>
      ) : (
        <p className="zc-widget-preview">{preview}</p>
      )}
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
