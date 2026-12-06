import { useRef } from "react";
import { resizeAdjacent } from "../lib/columnResize";
import { useCanvasStore } from "../store/canvasStore";
import type { CanvasCell } from "../types/canvas";

type ColumnResizeHandleProps = {
  rowId: string;
  leftCell: CanvasCell;
  rightCell: CanvasCell;
  /** Satır grid genişliği (px). */
  getRowWidth: () => number;
};

/**
 * Komşu hücreler arasında sürükle — span yeniden dağıtımı (12’lik grid).
 */
export function ColumnResizeHandle({
  rowId,
  leftCell,
  rightCell,
  getRowWidth,
}: ColumnResizeHandleProps) {
  const setRowCellSpans = useCanvasStore((s) => s.setRowCellSpans);
  const dragging = useRef(false);

  return (
    <button
      type="button"
      className="zc-col-resize"
      aria-label="Sütun genişliğini ayarla"
      title="Sürükleyerek genişlik ayarla"
      data-col-resize="1"
      onClick={(e) => e.stopPropagation()}
      onPointerDown={(e) => {
        e.preventDefault();
        e.stopPropagation();
        const target = e.currentTarget;
        target.setPointerCapture(e.pointerId);
        dragging.current = true;
        const startX = e.clientX;
        const startLeft = leftCell.span > 0 ? leftCell.span : 12;
        const startRight = rightCell.span > 0 ? rightCell.span : 12;
        const coalesce = `col-resize:${rowId}:${leftCell.id}:${rightCell.id}`;

        const onMove = (ev: PointerEvent) => {
          if (!dragging.current) return;
          const width = getRowWidth();
          const { left, right } = resizeAdjacent(
            startLeft,
            startRight,
            ev.clientX - startX,
            width,
          );
          setRowCellSpans(
            rowId,
            [
              { cellId: leftCell.id, span: left },
              { cellId: rightCell.id, span: right },
            ],
            "Sütun genişliği",
            coalesce,
          );
        };

        const onUp = (ev: PointerEvent) => {
          dragging.current = false;
          target.releasePointerCapture(ev.pointerId);
          window.removeEventListener("pointermove", onMove);
          window.removeEventListener("pointerup", onUp);
          window.removeEventListener("pointercancel", onUp);
        };

        window.addEventListener("pointermove", onMove);
        window.addEventListener("pointerup", onUp);
        window.addEventListener("pointercancel", onUp);
      }}
    >
      <span className="zc-col-resize-grip" aria-hidden />
    </button>
  );
}
