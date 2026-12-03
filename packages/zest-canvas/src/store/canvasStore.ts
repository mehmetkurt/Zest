import { create } from "zustand";
import { createId } from "../lib/ids";
import type { CanvasRow, CanvasWidget, WidgetType } from "../types/canvas";

export type Selection =
  | { kind: "row"; rowId: string }
  | { kind: "cell"; rowId: string; cellId: string }
  | { kind: "widget"; rowId: string; cellId: string; widgetId: string }
  | null;

interface CanvasState {
  pageId: string;
  rows: CanvasRow[];
  selection: Selection;
  dirty: boolean;
  setPageId: (pageId: string) => void;
  loadRows: (rows: CanvasRow[]) => void;
  select: (selection: Selection) => void;
  addRow: () => void;
  removeRow: (rowId: string) => void;
  addWidget: (rowId: string, cellId: string, type: WidgetType) => void;
  removeWidget: (rowId: string, cellId: string, widgetId: string) => void;
  updateWidget: (
    rowId: string,
    cellId: string,
    widgetId: string,
    patch: Partial<Pick<CanvasWidget, "type" | "configJson">>,
  ) => void;
  reorderWidgets: (rowId: string, cellId: string, orderedIds: string[]) => void;
  moveWidget: (
    from: { rowId: string; cellId: string; widgetId: string },
    to: { rowId: string; cellId: string; index: number },
  ) => void;
}

function emptyRow(): CanvasRow {
  return {
    id: createId("row"),
    cells: [
      {
        id: createId("cell"),
        span: 12,
        widgets: [],
      },
    ],
  };
}

function demoRows(pageId: string): CanvasRow[] {
  return [
    {
      id: createId("row"),
      cells: [
        {
          id: createId("cell"),
          span: 12,
          widgets: [
            {
              id: createId("wgt"),
              type: "heading",
              configJson: JSON.stringify({ text: `Sayfa ${pageId}` }),
            },
            {
              id: createId("wgt"),
              type: "text",
              configJson: JSON.stringify({
                text: "Temel canvas island — sürükle, seç, düzenle. PreviewHub senkronu sonraki faz.",
              }),
            },
          ],
        },
      ],
    },
  ];
}

export const useCanvasStore = create<CanvasState>((set, get) => ({
  pageId: "",
  rows: [],
  selection: null,
  dirty: false,

  setPageId: (pageId) => set({ pageId }),

  loadRows: (rows) => set({ rows, dirty: false, selection: null }),

  select: (selection) => set({ selection }),

  addRow: () =>
    set((state) => ({
      rows: [...state.rows, emptyRow()],
      dirty: true,
    })),

  removeRow: (rowId) =>
    set((state) => ({
      rows: state.rows.filter((r) => r.id !== rowId),
      selection:
        state.selection &&
        "rowId" in state.selection &&
        state.selection.rowId === rowId
          ? null
          : state.selection,
      dirty: true,
    })),

  addWidget: (rowId, cellId, type) =>
    set((state) => {
      const defaults: Record<WidgetType, string> = {
        heading: JSON.stringify({ text: "Yeni başlık" }),
        text: JSON.stringify({ text: "Yeni metin" }),
        image: JSON.stringify({ alt: "Görsel", src: "" }),
      };
      const widget: CanvasWidget = {
        id: createId("wgt"),
        type,
        configJson: defaults[type],
      };
      return {
        dirty: true,
        selection: { kind: "widget", rowId, cellId, widgetId: widget.id },
        rows: state.rows.map((row) =>
          row.id !== rowId
            ? row
            : {
                ...row,
                cells: row.cells.map((cell) =>
                  cell.id !== cellId
                    ? cell
                    : { ...cell, widgets: [...cell.widgets, widget] },
                ),
              },
        ),
      };
    }),

  removeWidget: (rowId, cellId, widgetId) =>
    set((state) => ({
      dirty: true,
      selection:
        state.selection?.kind === "widget" &&
        state.selection.widgetId === widgetId
          ? null
          : state.selection,
      rows: state.rows.map((row) =>
        row.id !== rowId
          ? row
          : {
              ...row,
              cells: row.cells.map((cell) =>
                cell.id !== cellId
                  ? cell
                  : {
                      ...cell,
                      widgets: cell.widgets.filter((w) => w.id !== widgetId),
                    },
              ),
            },
      ),
    })),

  updateWidget: (rowId, cellId, widgetId, patch) =>
    set((state) => ({
      dirty: true,
      rows: state.rows.map((row) =>
        row.id !== rowId
          ? row
          : {
              ...row,
              cells: row.cells.map((cell) =>
                cell.id !== cellId
                  ? cell
                  : {
                      ...cell,
                      widgets: cell.widgets.map((w) =>
                        w.id !== widgetId ? w : { ...w, ...patch },
                      ),
                    },
              ),
            },
      ),
    })),

  reorderWidgets: (rowId, cellId, orderedIds) =>
    set((state) => ({
      dirty: true,
      rows: state.rows.map((row) =>
        row.id !== rowId
          ? row
          : {
              ...row,
              cells: row.cells.map((cell) => {
                if (cell.id !== cellId) return cell;
                const map = new Map(cell.widgets.map((w) => [w.id, w]));
                const widgets = orderedIds
                  .map((id) => map.get(id))
                  .filter((w): w is CanvasWidget => Boolean(w));
                return { ...cell, widgets };
              }),
            },
      ),
    })),

  moveWidget: (from, to) => {
    const state = get();
    let moving: CanvasWidget | undefined;

    const without = state.rows.map((row) => {
      if (row.id !== from.rowId) return row;
      return {
        ...row,
        cells: row.cells.map((cell) => {
          if (cell.id !== from.cellId) return cell;
          const remaining = cell.widgets.filter((w) => {
            if (w.id === from.widgetId) {
              moving = w;
              return false;
            }
            return true;
          });
          return { ...cell, widgets: remaining };
        }),
      };
    });

    if (!moving) return;

    const next = without.map((row) => {
      if (row.id !== to.rowId) return row;
      return {
        ...row,
        cells: row.cells.map((cell) => {
          if (cell.id !== to.cellId) return cell;
          const widgets = [...cell.widgets];
          widgets.splice(to.index, 0, moving!);
          return { ...cell, widgets };
        }),
      };
    });

    set({
      rows: next,
      dirty: true,
      selection: {
        kind: "widget",
        rowId: to.rowId,
        cellId: to.cellId,
        widgetId: from.widgetId,
      },
    });
  },
}));

export function bootstrapCanvas(pageId: string): void {
  useCanvasStore.getState().setPageId(pageId);
  useCanvasStore.getState().loadRows(demoRows(pageId || "demo"));
}
