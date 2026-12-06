import {
  DndContext,
  DragOverlay,
  closestCenter,
  type DragEndEvent,
  type DragStartEvent,
} from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { useEffect, useMemo, useState } from "react";
import { useCanvasDndSensors } from "../dnd/sensors";
import { useAutosave } from "../hooks/useAutosave";
import { usePreviewPublisher } from "../hooks/usePreviewPublisher";
import { selectionPath } from "../lib/selectionPath";
import { FallbackShell, StudioShell } from "../modes";
import { useCanvasStore } from "../store/canvasStore";
import type { CanvasWidget } from "../types/canvas";
import { widgetRegistry } from "../widgets/registry";
import { AreaBanner } from "./AreaBanner";
import { AreaBridgeBoard } from "./AreaBridgeBoard";
import { RowBlock } from "./RowBlock";
import { SettingsDrawer } from "./SettingsDrawer";
import { Toolbar } from "./Toolbar";
import { WidgetPalette, parsePaletteType } from "./WidgetPalette";

export interface CanvasAppProps {
  hubUrl?: string;
  draftToken?: string;
  previewUrl?: string;
  /** Zest.Studio aktif → immersive studio chrome; aksi halde fallback */
  studioMode?: boolean;
  /** Immersive Close hedefi (liste / returnUrl). */
  closeUrl?: string;
  immersive?: boolean;
}

type ActiveDrag =
  | { kind: "widget"; widget: CanvasWidget }
  | { kind: "palette"; type: string }
  | null;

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

function resolveDropTarget(overId: string): {
  rowId: string;
  cellId: string;
  index: number;
} | null {
  if (overId.startsWith("cell:")) {
    const [, rowId, cellId] = overId.split(":");
    if (!rowId || !cellId) return null;
    const targetCell = useCanvasStore
      .getState()
      .rows.find((r) => r.id === rowId)
      ?.cells.find((c) => c.id === cellId);
    if (!targetCell) return null;
    return { rowId, cellId, index: targetCell.widgets.length };
  }

  const overWidget = locateWidget(overId);
  if (!overWidget) return null;
  return {
    rowId: overWidget.rowId,
    cellId: overWidget.cellId,
    index: overWidget.index,
  };
}

export function CanvasApp(props: CanvasAppProps = {}) {
  const rows = useCanvasStore((s) => s.rows);
  const pageId = useCanvasStore((s) => s.pageId);
  const previewDevice = useCanvasStore((s) => s.previewDevice);
  const activeArea = useCanvasStore((s) => s.activeArea);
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
  const hydrated = useCanvasStore((s) => s.hydrated);
  const hydrateError = useCanvasStore((s) => s.hydrateError);
  const { status: publisherStatus } = usePreviewPublisher({
    hubUrl,
    draftToken,
    pageId,
    enabled: Boolean(draftToken && pageId && hydrated),
  });
  const {
    status: autosaveStatus,
    detail: autosaveDetail,
    flush: flushDraft,
  } = useAutosave({
    enabled: Boolean(pageId && hydrated),
  });

  // Host Yayınla formu submit öncesi flush (studio-shell.js köprüsü).
  useEffect(() => {
    const w = window as Window & {
      __zestCanvasFlushDraft?: () => Promise<void>;
    };
    w.__zestCanvasFlushDraft = flushDraft;
    return () => {
      if (w.__zestCanvasFlushDraft === flushDraft) {
        delete w.__zestCanvasFlushDraft;
      }
    };
  }, [flushDraft]);

  const dirty = useCanvasStore((s) => s.dirty);
  const [activeDrag, setActiveDrag] = useState<ActiveDrag>(null);
  const undo = useCanvasStore((s) => s.undo);
  const redo = useCanvasStore((s) => s.redo);
  const copyStructure = useCanvasStore((s) => s.copyStructure);
  const pasteStructure = useCanvasStore((s) => s.pasteStructure);
  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const deleteSelection = useCanvasStore((s) => s.deleteSelection);
  const drawerOpen = selection != null;

  // Kaydedilmedi uyarısı — tarayıcı kapat / yenile (Save ≠ Publish)
  useEffect(() => {
    if (!dirty) return;
    const onBeforeUnload = (event: BeforeUnloadEvent) => {
      event.preventDefault();
      event.returnValue = "";
    };
    window.addEventListener("beforeunload", onBeforeUnload);
    return () => window.removeEventListener("beforeunload", onBeforeUnload);
  }, [dirty]);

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
        return;
      }
      // Medya / relation dialog açıkken Esc/Delete dialog’a bırak
      const dialogOpen = Boolean(
        document.querySelector(
          ".zc-media-backdrop, .zc-relation-backdrop, [role='dialog'][aria-modal='true']",
        ),
      );
      if (dialogOpen) return;

      const key = event.key;
      const lower = key.toLowerCase();
      const mod = event.ctrlKey || event.metaKey;

      if (key === "Escape") {
        event.preventDefault();
        select(null);
        return;
      }

      if (
        (key === "Delete" || key === "Backspace") &&
        !mod &&
        !event.altKey
      ) {
        event.preventDefault();
        deleteSelection();
        return;
      }

      // Shift+Z (mod yok) → redo; Ctrl/Cmd+Z → undo; Ctrl/Cmd+Shift+Z|Y → redo
      if (!mod && event.shiftKey && lower === "z" && !event.altKey) {
        event.preventDefault();
        redo();
        return;
      }

      if (!mod) return;

      if (lower === "z" && !event.shiftKey) {
        event.preventDefault();
        undo();
      } else if (lower === "y" || (lower === "z" && event.shiftKey)) {
        event.preventDefault();
        redo();
      } else if (lower === "c") {
        // Başarısızsa OS metin kopyasına izin ver
        if (copyStructure()) event.preventDefault();
      } else if (lower === "v") {
        if (pasteStructure()) event.preventDefault();
      } else if (lower === "d") {
        if (duplicateStructure()) event.preventDefault();
      } else if (lower === "s") {
        event.preventDefault();
        void flushDraft();
      }
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [
    undo,
    redo,
    copyStructure,
    pasteStructure,
    duplicateStructure,
    deleteSelection,
    select,
    flushDraft,
  ]);

  const sensors = useCanvasDndSensors();

  const onDragStart = (event: DragStartEvent) => {
    const id = String(event.active.id);
    const paletteType = parsePaletteType(id);
    if (paletteType) {
      setActiveDrag({ kind: "palette", type: paletteType });
      return;
    }
    const located = locateWidget(id);
    setActiveDrag(
      located ? { kind: "widget", widget: located.widget } : null,
    );
  };

  const onDragEnd = (event: DragEndEvent) => {
    setActiveDrag(null);
    const { active, over } = event;
    if (!over) return;

    const activeId = String(active.id);
    const overId = String(over.id);
    const paletteType = parsePaletteType(activeId);

    if (paletteType) {
      const target = resolveDropTarget(overId);
      if (!target) return;
      addWidget(target.rowId, target.cellId, paletteType, target.index);
      return;
    }

    const from = locateWidget(activeId);
    if (!from) return;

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

  const overlayLabel =
    activeDrag?.kind === "palette"
      ? widgetRegistry.labelFor(activeDrag.type)
      : activeDrag?.kind === "widget"
        ? widgetRegistry.labelFor(activeDrag.widget.type)
        : null;

  const studioMode = props.studioMode === true;
  const path = useMemo(
    () => selectionPath(rows, selection, activeArea),
    [rows, selection, activeArea],
  );

  const toolbar = (
    <Toolbar
      previewUrl={props.previewUrl}
      publisherStatus={publisherStatus}
      autosaveStatus={autosaveStatus}
      autosaveDetail={autosaveDetail}
      studioMode={studioMode}
      closeUrl={props.closeUrl}
      immersive={props.immersive}
      onSaveDraft={flushDraft}
    />
  );

  const hydrateBanner = hydrateError ? (
    <p className="zc-hydrate-error" role="status">
      Taslak yüklenemedi: {hydrateError}. Yerel demo satırlar gösteriliyor.
    </p>
  ) : null;

  const contentBoard = (
    <>
      <AreaBanner
        area="content"
        empty={rows.length === 0}
        rowCount={rows.length}
      />
      {rows.length === 0 ? (
        <div className="zc-empty-board zc-area-empty" data-area="content">
          <p className="zc-area-empty-lead">
            <code>main</code> Area boş — henüz satır yok.
          </p>
          <p>Boş satır ekleyin veya soldan bir Yapı / kalıp seçin.</p>
          <button type="button" className="zc-btn" onClick={addRow}>
            İlk satırı ekle
          </button>
        </div>
      ) : (
        rows.map((row) => (
          <RowBlock
            key={row.id}
            row={row}
            selected={selection?.kind === "row" && selection.rowId === row.id}
            selectedCellId={
              selection && "cellId" in selection ? selection.cellId : null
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
            onRemoveWidget={(cellId, widgetId) =>
              removeWidget(row.id, cellId, widgetId)
            }
          />
        ))
      )}
    </>
  );

  const board = (
    <div
      className={`zc-device-frame zc-device-frame--${previewDevice}`}
      data-preview-device={previewDevice}
      onClick={() => {
        // F3: yalnız board boş tık — properties/palette root’ta değil (Mehmet offcanvas bug)
        select(null);
      }}
    >
      <div className="zc-board" data-area={activeArea}>
        {activeArea === "content" ? (
          contentBoard
        ) : (
          <AreaBridgeBoard area={activeArea} />
        )}
      </div>
    </div>
  );

  const breadcrumb = (
    <ol className="zc-path-list">
      {path.map((seg, i) => (
        <li key={`${seg.kind}-${seg.id}`}>
          {i > 0 ? <span className="zc-path-sep">/</span> : null}
          <span data-kind={seg.kind}>{seg.label}</span>
        </li>
      ))}
    </ol>
  );

  const body = studioMode ? (
    <StudioShell
      toolbar={toolbar}
      breadcrumb={breadcrumb}
      status={hydrateBanner}
      palette={<WidgetPalette />}
      board={board}
      properties={<SettingsDrawer variant="rail" />}
    />
  ) : (
    <FallbackShell toolbar={toolbar}>
      {hydrateBanner}
      <div className={`zc-body${drawerOpen ? " is-drawer-open" : ""}`}>
        <WidgetPalette />
        {board}
        <SettingsDrawer variant="drawer" />
      </div>
    </FallbackShell>
  );

  return (
    <div
      className={`zc-root${studioMode ? " zc-root--studio" : " zc-root--fallback"}`}
      data-studio={studioMode ? "1" : "0"}
    >
      <DndContext
        sensors={sensors}
        collisionDetection={closestCenter}
        onDragStart={onDragStart}
        onDragEnd={onDragEnd}
        onDragCancel={() => setActiveDrag(null)}
      >
        {body}
        <DragOverlay dropAnimation={null}>
          {overlayLabel ? (
            <div
              className={`zc-widget is-overlay${
                activeDrag?.kind === "palette" ? " is-palette" : ""
              }`}
            >
              <span className="zc-widget-type">{overlayLabel}</span>
              {activeDrag?.kind === "palette" ? (
                <p className="zc-widget-preview">Hücreye bırak</p>
              ) : null}
            </div>
          ) : null}
        </DragOverlay>
      </DndContext>
    </div>
  );
}
