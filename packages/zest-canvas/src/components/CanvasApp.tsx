import {
  DndContext,
  DragOverlay,
  PointerSensor,
  closestCenter,
  useSensor,
  useSensors,
  type DragEndEvent,
  type DragStartEvent,
} from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { useEffect, useState } from "react";
import { usePreviewPublisher } from "../hooks/usePreviewPublisher";
import { useCanvasStore } from "../store/canvasStore";
import type { CanvasWidget } from "../types/canvas";
import { widgetRegistry } from "../widgets/registry";
import { Inspector } from "./Inspector";
import { RowBlock } from "./RowBlock";
import { Toolbar } from "./Toolbar";

export interface CanvasAppProps {
  hubUrl?: string;
  draftToken?: string;
  previewUrl?: string;
}

function locateWidget(widgetId: string) {
  const rows = useCanvasStore.getState().rows;
  for (const row of rows) {
    for (const cell of row.cells) {
      const index = cell.widgets.findIndex((w) => w.id === widgetId);
      if (index >= 0) {
        return { rowId: row.id, cellId: cell.id, index, widget: cell.widgets[index]! };
      }
    }
  }
  return null;
}

export function CanvasApp(props: CanvasAppProps = {}) {
  const rows = useCanvasStore((s) => s.rows);
  const pageId = useCanvasStore((s) => s.pageId);
  const selection = useCanvasStore((s) => s.selection);
  const select = useCanvasStore((s) => s.select);
  const addRow = useCanvasStore((s) => s.addRow);
  const removeRow = useCanvasStore((s) => s.removeRow);
  const addWidget = useCanvasStore((s) => s.addWidget);
  const removeWidget = useCanvasStore((s) => s.removeWidget);
  const reorderWidgets = useCanvasStore((s) => s.reorderWidgets);
  const moveWidget = useCanvasStore((s) => s.moveWidget);

  const hubUrl = props.hubUrl ?? "/hubs/preview";
  const draftToken = props.draftToken ?? "";
  const { status: publisherStatus } = usePreviewPublisher({
    hubUrl,
    draftToken,
    pageId,
    enabled: Boolean(draftToken && pageId),
  });

  const [activeWidget, setActiveWidget] = useState<CanvasWidget | null>(null);
  const undo = useCanvasStore((s) => s.undo);
  const redo = useCanvasStore((s) => s.redo);

  useEffect(() => {
    const onKey = (event: KeyboardEvent) => {
      const target = event.target;
      if (
        target instanceof HTMLElement &&
        (target.tagName === "INPUT" ||
          target.tagName === "TEXTAREA" ||
          target.tagName === "SELECT" ||
          target.isContentEditable)
      ) {
        // Alan içindeyken Ctrl+Z tarayıcı varsayılanına bırak — toolbar ile geçmiş ayrı.
        return;
      }
      const mod = event.ctrlKey || event.metaKey;
      if (!mod) return;
      const key = event.key.toLowerCase();
      if (key === "z" && !event.shiftKey) {
        event.preventDefault();
        undo();
      } else if (key === "y" || (key === "z" && event.shiftKey)) {
        event.preventDefault();
        redo();
      }
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [undo, redo]);

  const sensors = useSensors(
    useSensor(PointerSensor, { activationConstraint: { distance: 6 } }),
  );

  const onDragStart = (event: DragStartEvent) => {
    const located = locateWidget(String(event.active.id));
    setActiveWidget(located?.widget ?? null);
  };

  const onDragEnd = (event: DragEndEvent) => {
    setActiveWidget(null);
    const { active, over } = event;
    if (!over) return;

    const from = locateWidget(String(active.id));
    if (!from) return;

    const overId = String(over.id);
    if (overId.startsWith("cell:")) {
      const [, rowId, cellId] = overId.split(":");
      if (!rowId || !cellId) return;
      const targetCell = useCanvasStore
        .getState()
        .rows.find((r) => r.id === rowId)
        ?.cells.find((c) => c.id === cellId);
      if (!targetCell) return;
      if (from.rowId === rowId && from.cellId === cellId) return;
      moveWidget(
        { rowId: from.rowId, cellId: from.cellId, widgetId: from.widget.id },
        { rowId, cellId, index: targetCell.widgets.length },
      );
      return;
    }

    const to = locateWidget(overId);
    if (!to) return;

    if (from.rowId === to.rowId && from.cellId === to.cellId) {
      const cell = useCanvasStore
        .getState()
        .rows.find((r) => r.id === from.rowId)
        ?.cells.find((c) => c.id === from.cellId);
      if (!cell) return;
      const oldIndex = cell.widgets.findIndex((w) => w.id === from.widget.id);
      const newIndex = cell.widgets.findIndex((w) => w.id === to.widget.id);
      if (oldIndex < 0 || newIndex < 0 || oldIndex === newIndex) return;
      const ordered = arrayMove(
        cell.widgets.map((w) => w.id),
        oldIndex,
        newIndex,
      );
      reorderWidgets(from.rowId, from.cellId, ordered);
      return;
    }

    moveWidget(
      { rowId: from.rowId, cellId: from.cellId, widgetId: from.widget.id },
      { rowId: to.rowId, cellId: to.cellId, index: to.index },
    );
  };

  return (
    <div className="zc-root" onClick={() => select(null)}>
      <Toolbar
        previewUrl={props.previewUrl}
        publisherStatus={publisherStatus}
      />
      <div className="zc-body">
        <DndContext
          sensors={sensors}
          collisionDetection={closestCenter}
          onDragStart={onDragStart}
          onDragEnd={onDragEnd}
        >
          <div className="zc-board">
            {rows.length === 0 ? (
              <div className="zc-empty-board">
                <p>Henüz satır yok.</p>
                <button type="button" className="zc-btn" onClick={addRow}>
                  İlk satırı ekle
                </button>
              </div>
            ) : (
              rows.map((row) => (
                <RowBlock
                  key={row.id}
                  row={row}
                  selected={
                    selection?.kind === "row" && selection.rowId === row.id
                  }
                  selectedCellId={
                    selection && "cellId" in selection
                      ? selection.cellId
                      : null
                  }
                  selectedWidgetId={
                    selection?.kind === "widget" ? selection.widgetId : null
                  }
                  onSelectRow={() => select({ kind: "row", rowId: row.id })}
                  onRemoveRow={() => removeRow(row.id)}
                  onSelectCell={(cellId) =>
                    select({ kind: "cell", rowId: row.id, cellId })
                  }
                  onSelectWidget={(cellId, widgetId) =>
                    select({
                      kind: "widget",
                      rowId: row.id,
                      cellId,
                      widgetId,
                    })
                  }
                  onAddWidget={(cellId, type) =>
                    addWidget(row.id, cellId, type)
                  }
                  onRemoveWidget={(cellId, widgetId) =>
                    removeWidget(row.id, cellId, widgetId)
                  }
                />
              ))
            )}
          </div>
          <DragOverlay>
            {activeWidget ? (
              <div className="zc-widget is-overlay">
                <span className="zc-widget-type">
                  {widgetRegistry.labelFor(activeWidget.type)}
                </span>
              </div>
            ) : null}
          </DragOverlay>
        </DndContext>
        <Inspector />
      </div>
    </div>
  );
}
