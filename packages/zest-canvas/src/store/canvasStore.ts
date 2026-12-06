import { create } from "zustand";
import { createId } from "../lib/ids";
import {
  applySpansToRow,
  COLUMN_PRESETS,
  emptyCell,
  equalSpans,
} from "../lib/columnResize";
import {
  emptyNestedRow,
  findRowDeep,
  findWidgetDeep,
  hostWidgetTypeForRow,
  patchWidgetInTree,
  removeRowInTree,
  removeWidgetInTree,
  updateCellInTree,
  updateHostNestedRows,
  updateRowInTree,
} from "../lib/nestedRows";
import { fetchPageDraft } from "../lib/pagesApi";
import {
  extractStructure,
  pasteStructureBelow,
  type StructureClipboardPayload,
} from "../lib/structureClipboard";
import {
  canMoveRootRow,
  canMoveWidgetRelative,
  moveRootRow,
  moveWidgetRelative,
} from "../lib/structureMove";
import { buildPatternRows, getCanvasPattern } from "../patterns";
import {
  DEFAULT_LAYOUT_AREA,
  normalizeLayoutArea,
  type LayoutArea,
} from "../core/layoutAreas";
import { canDrop } from "../registry/dropPolicies";
import { widgetRegistry } from "../widgets/registry";
import type {
  CanvasCell,
  CanvasRow,
  CanvasWidget,
  WidgetType,
} from "../types/canvas";
import type { Selection } from "../types/selection";

export type { Selection };

const MAX_HISTORY = 50;
const COALESCE_MS = 600;

/** Anlamlı undo kaydı — etiket + satır anlık görüntüsü. */
export type HistoryEntry = {
  label: string;
  rows: CanvasRow[];
  at: number;
};

export type PreviewDevice = "desktop" | "tablet" | "mobile";

export type ServerDraftMeta = {
  title: string;
  slug: string;
  rows: CanvasRow[];
  latestRevisionNumber: number;
  hasUnpublishedChanges: boolean;
  updatedAtUtc?: string;
};

let coalesceKey: string | null = null;
let coalesceTimer: ReturnType<typeof setTimeout> | null = null;

function clearCoalesce(): void {
  coalesceKey = null;
  if (coalesceTimer) {
    clearTimeout(coalesceTimer);
    coalesceTimer = null;
  }
}

/** Aynı tuş için kısa pencerede history birleştir (metin yazımı). */
function shouldRecordHistory(key: string | null): boolean {
  if (key === null) {
    clearCoalesce();
    return true;
  }
  if (coalesceKey === key) {
    if (coalesceTimer) clearTimeout(coalesceTimer);
    coalesceTimer = setTimeout(() => {
      coalesceKey = null;
      coalesceTimer = null;
    }, COALESCE_MS);
    return false;
  }
  coalesceKey = key;
  if (coalesceTimer) clearTimeout(coalesceTimer);
  coalesceTimer = setTimeout(() => {
    coalesceKey = null;
    coalesceTimer = null;
  }, COALESCE_MS);
  return true;
}

function cloneRows(rows: CanvasRow[]): CanvasRow[] {
  return structuredClone(rows);
}

interface CanvasState {
  pageId: string;
  title: string;
  slug: string;
  rows: CanvasRow[];
  selection: Selection;
  /** Layout Area — palette + StudioDropPolicy (content birincil). */
  activeArea: LayoutArea;
  dirty: boolean;
  hydrated: boolean;
  hydrateError?: string;
  latestRevisionNumber: number;
  hasUnpublishedChanges: boolean;
  past: HistoryEntry[];
  future: HistoryEntry[];
  /** Canvas cihaz önizleme çerçevesi (Website Edit). */
  previewDevice: PreviewDevice;
  /** Yapı panosu (row/cell/widget) — OS clipboard değil. */
  structureClipboard: StructureClipboardPayload | null;
  setActiveArea: (area: LayoutArea | string) => void;
  setPreviewDevice: (device: PreviewDevice) => void;
  /** Geçmişte N adım geri (1 = tek undo). */
  undoTo: (steps: number) => void;
  setPageId: (pageId: string) => void;
  loadRows: (rows: CanvasRow[]) => void;
  applyServerDraft: (meta: ServerDraftMeta) => void;
  markSaved: (
    meta: Omit<ServerDraftMeta, "rows"> & { updatedAtUtc?: string },
  ) => void;
  setTitleSlug: (title: string, slug: string) => void;
  select: (selection: Selection) => void;
  addRow: () => void;
  /** Hazır blok kalıbını draft sonuna ekler (marketplace yok). */
  insertPattern: (patternId: string) => boolean;
  removeRow: (rowId: string) => void;
  /** Satır stil / yapı alanları (gap, padding, background…). */
  updateRow: (
    rowId: string,
    patch: Partial<
      Pick<CanvasRow, "gap" | "visibility" | "background" | "padding" | "align">
    >,
  ) => void;
  /** Hücre span / align. */
  updateCell: (
    rowId: string,
    cellId: string,
    patch: Partial<Pick<CanvasCell, "span" | "align">>,
  ) => void;
  /**
   * Aynı satırda birden fazla hücrenin span’ini günceller (drag resize).
   * Hücre sayısı değişmez; bilinmeyen cellId yok sayılır.
   */
  setRowCellSpans: (
    rowId: string,
    spans: { cellId: string; span: number }[],
    label?: string,
    coalesce?: string | null,
  ) => void;
  /** Oran preset uygula (gerekirse hücre sayısı reshape). */
  applyColumnPreset: (rowId: string, presetId: string) => boolean;
  /** Satıra eşit paylı boş hücre ekler (max 4). */
  addCellToRow: (rowId: string) => boolean;
  /** Boş hücreyi siler; widget’lıysa birleştirmeyi reddeder (son hücre hariç). */
  removeCellFromRow: (rowId: string, cellId: string) => boolean;
  addWidget: (
    rowId: string,
    cellId: string,
    type: WidgetType,
    index?: number,
  ) => void;
  removeWidget: (rowId: string, cellId: string, widgetId: string) => void;
  updateWidget: (
    rowId: string,
    cellId: string,
    widgetId: string,
    patch: Partial<Pick<CanvasWidget, "type" | "configJson" | "nestedRows">>,
  ) => void;
  /** Seçili row/widget sil; cell/area → seçimi temizle. */
  deleteSelection: () => boolean;
  /** Host widget altına boş NestedRows satırı ekler. */
  addNestedRow: (
    hostRowId: string,
    hostCellId: string,
    hostWidgetId: string,
  ) => void;
  /** NestedRows satırını siler (kök veya iç). */
  removeNestedRow: (nestedRowId: string) => void;
  reorderWidgets: (rowId: string, cellId: string, orderedIds: string[]) => void;
  moveWidget: (
    from: { rowId: string; cellId: string; widgetId: string },
    to: { rowId: string; cellId: string; index: number },
  ) => void;
  undo: () => void;
  redo: () => void;
  /** Seçili yapıyı panoya alır. */
  copyStructure: () => boolean;
  /** Panodaki yapıyı seçimin altına yapıştırır (+ history). */
  pasteStructure: () => boolean;
  /** Kopyala + hemen altına yapıştır. */
  duplicateStructure: () => boolean;
  /** Kök satırı yukarı/aşağı (−1 / +1). */
  moveRow: (rowId: string, delta: -1 | 1) => boolean;
  /** Seçili/verilen widget’ı hücre içinde yukarı/aşağı. */
  moveWidgetById: (widgetId: string, delta: -1 | 1) => boolean;
  canMoveRow: (rowId: string, delta: -1 | 1) => boolean;
  canMoveWidgetById: (widgetId: string, delta: -1 | 1) => boolean;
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
                text: "Canvas — palette, kalıp inserter, ayar çekmecesi, registry, undo/redo, medya picker.",
              }),
            },
          ],
        },
      ],
    },
  ];
}

type Mutator = (
  state: CanvasState,
) => Partial<
  Pick<CanvasState, "rows" | "selection" | "dirty" | "past" | "future">
>;

function pushHistory(
  past: HistoryEntry[],
  rows: CanvasRow[],
  label: string,
): HistoryEntry[] {
  return [
    ...past,
    { label, rows: cloneRows(rows), at: Date.now() },
  ].slice(-MAX_HISTORY);
}

function withHistory(
  set: (
    partial:
      | Partial<CanvasState>
      | ((state: CanvasState) => Partial<CanvasState>),
  ) => void,
  get: () => CanvasState,
  mutate: Mutator,
  label: string,
  coalesce: string | null = null,
): void {
  const state = get();
  const patch = mutate(state);
  if (!patch.rows) {
    set(patch);
    return;
  }

  const record = shouldRecordHistory(coalesce);
  if (record) {
    set({
      ...patch,
      past: pushHistory(state.past, state.rows, label),
      future: [],
    });
  } else {
    set(patch);
  }
}

export const useCanvasStore = create<CanvasState>((set, get) => ({
  pageId: "",
  title: "",
  slug: "",
  rows: [],
  selection: null,
  activeArea: DEFAULT_LAYOUT_AREA,
  dirty: false,
  hydrated: false,
  hydrateError: undefined,
  latestRevisionNumber: 0,
  hasUnpublishedChanges: false,
  past: [],
  future: [],
  previewDevice: "desktop",
  structureClipboard: null,

  setPreviewDevice: (device) => set({ previewDevice: device }),

  setActiveArea: (area) => {
    const next = normalizeLayoutArea(area);
    set({
      activeArea: next,
      // B4: Area inspect — switcher seçimi Properties rail’e taşır
      selection: { kind: "area", area: next },
    });
  },

  setPageId: (pageId) => set({ pageId }),

  loadRows: (rows) => {
    clearCoalesce();
    set({ rows, dirty: false, selection: null, past: [], future: [] });
  },

  applyServerDraft: (meta) => {
    clearCoalesce();
    set({
      title: meta.title,
      slug: meta.slug,
      rows: meta.rows,
      dirty: false,
      hydrated: true,
      hydrateError: undefined,
      latestRevisionNumber: meta.latestRevisionNumber,
      hasUnpublishedChanges: meta.hasUnpublishedChanges,
      selection: null,
      past: [],
      future: [],
    });
  },

  markSaved: (meta) =>
    set({
      dirty: false,
      title: meta.title,
      slug: meta.slug,
      latestRevisionNumber: meta.latestRevisionNumber,
      hasUnpublishedChanges: meta.hasUnpublishedChanges,
    }),

  setTitleSlug: (title, slug) =>
    set((state) => ({
      title,
      slug,
      dirty: state.title !== title || state.slug !== slug ? true : state.dirty,
    })),

  select: (selection) => set({ selection }),

  addRow: () =>
    withHistory(
      set,
      get,
      (state) => ({
        rows: [...state.rows, emptyRow()],
        dirty: true,
      }),
      "Satır ekle",
    ),

  insertPattern: (patternId) => {
    const pattern = getCanvasPattern(patternId);
    if (!pattern) return false;
    const built = buildPatternRows(pattern);
    if (built.length === 0) return false;
    withHistory(
      set,
      get,
      (state) => {
        const rows = [...state.rows, ...built];
        const last = built[built.length - 1]!;
        const lastCell = last.cells[last.cells.length - 1];
        const lastWidget = lastCell?.widgets[lastCell.widgets.length - 1];
        return {
          rows,
          dirty: true,
          selection:
            lastWidget && lastCell
              ? {
                  kind: "widget",
                  rowId: last.id,
                  cellId: lastCell.id,
                  widgetId: lastWidget.id,
                }
              : { kind: "row", rowId: last.id },
        };
      },
      `Kalıp: ${pattern.label}`,
    );
    return true;
  },

  removeRow: (rowId) =>
    withHistory(
      set,
      get,
      (state) => ({
        rows: removeRowInTree(state.rows, rowId),
        selection:
          state.selection &&
          "rowId" in state.selection &&
          state.selection.rowId === rowId
            ? null
            : state.selection,
        dirty: true,
      }),
      "Satır sil",
    ),

  updateRow: (rowId, patch) =>
    withHistory(
      set,
      get,
      (state) => {
        if (!findRowDeep(state.rows, rowId)) return state;
        return {
          dirty: true,
          rows: updateRowInTree(state.rows, rowId, (row) => ({
            ...row,
            ...patch,
          })),
        };
      },
      "Satır stil",
      `row-style:${rowId}`,
    ),

  updateCell: (rowId, cellId, patch) =>
    withHistory(
      set,
      get,
      (state) => {
        const found = findRowDeep(state.rows, rowId);
        if (!found?.row.cells.some((c) => c.id === cellId)) return state;
        const nextSpan =
          typeof patch.span === "number" && Number.isFinite(patch.span)
            ? Math.min(12, Math.max(1, Math.round(patch.span)))
            : undefined;
        return {
          dirty: true,
          rows: updateCellInTree(state.rows, rowId, cellId, (cell) => ({
            ...cell,
            ...(nextSpan != null ? { span: nextSpan } : null),
            ...(patch.align !== undefined ? { align: patch.align } : null),
          })),
        };
      },
      "Hücre stil",
      `cell-style:${rowId}:${cellId}`,
    ),

  setRowCellSpans: (rowId, spans, label = "Sütun genişliği", coalesce = null) =>
    withHistory(
      set,
      get,
      (state) => {
        const found = findRowDeep(state.rows, rowId);
        if (!found) return state;
        const map = new Map(
          spans.map((s) => [
            s.cellId,
            Math.min(12, Math.max(1, Math.round(s.span))),
          ]),
        );
        if (map.size === 0) return state;
        let changed = false;
        const nextCells = found.row.cells.map((cell) => {
          const span = map.get(cell.id);
          if (span == null || span === cell.span) return cell;
          changed = true;
          return { ...cell, span };
        });
        if (!changed) return state;
        return {
          dirty: true,
          rows: updateRowInTree(state.rows, rowId, (row) => ({
            ...row,
            cells: nextCells,
          })),
        };
      },
      label,
      coalesce,
    ),

  applyColumnPreset: (rowId, presetId) => {
    const preset = COLUMN_PRESETS.find((p) => p.id === presetId);
    if (!preset) return false;
    let applied = false;
    withHistory(
      set,
      get,
      (state) => {
        const found = findRowDeep(state.rows, rowId);
        if (!found) return state;
        const next = applySpansToRow(found.row, preset.spans);
        applied = true;
        return {
          dirty: true,
          selection: { kind: "row", rowId },
          rows: updateRowInTree(state.rows, rowId, () => next),
        };
      },
      `Sütun oranı · ${preset.label}`,
    );
    return applied;
  },

  addCellToRow: (rowId) => {
    let ok = false;
    withHistory(
      set,
      get,
      (state) => {
        const found = findRowDeep(state.rows, rowId);
        if (!found || found.row.cells.length >= 4) return state;
        const count = found.row.cells.length + 1;
        const spans = equalSpans(count);
        const withNew = {
          ...found.row,
          cells: [...found.row.cells, emptyCell(spans[spans.length - 1]!)],
        };
        const next = applySpansToRow(withNew, spans);
        ok = true;
        return {
          dirty: true,
          selection: {
            kind: "cell",
            rowId,
            cellId: next.cells[next.cells.length - 1]!.id,
          },
          rows: updateRowInTree(state.rows, rowId, () => next),
        };
      },
      "Hücre ekle",
    );
    return ok;
  },

  removeCellFromRow: (rowId, cellId) => {
    let ok = false;
    withHistory(
      set,
      get,
      (state) => {
        const found = findRowDeep(state.rows, rowId);
        if (!found || found.row.cells.length <= 1) return state;
        const target = found.row.cells.find((c) => c.id === cellId);
        if (!target) return state;
        if (target.widgets.length > 0) return state;
        const remaining = found.row.cells.filter((c) => c.id !== cellId);
        const spans = equalSpans(remaining.length);
        const next = applySpansToRow({ ...found.row, cells: remaining }, spans);
        ok = true;
        return {
          dirty: true,
          selection:
            state.selection?.kind === "cell" &&
            state.selection.rowId === rowId &&
            state.selection.cellId === cellId
              ? { kind: "row", rowId }
              : state.selection,
          rows: updateRowInTree(state.rows, rowId, () => next),
        };
      },
      "Hücre sil",
    );
    return ok;
  },

  addWidget: (rowId, cellId, type, index) =>
    withHistory(
      set,
      get,
      (state) => {
        const definition = widgetRegistry.get(type);
        if (!definition) return state;

        const parentType = hostWidgetTypeForRow(state.rows, rowId);
        if (!canDrop(definition, state.activeArea, parentType)) {
          return state;
        }
        const widget: CanvasWidget = {
          id: createId("wgt"),
          type,
          configJson: widgetRegistry.defaultConfigJson(type),
        };
        return {
          dirty: true,
          selection: { kind: "widget", rowId, cellId, widgetId: widget.id },
          rows: updateCellInTree(state.rows, rowId, cellId, (cell) => {
            const widgets = [...cell.widgets];
            const at =
              typeof index === "number" && index >= 0
                ? Math.min(index, widgets.length)
                : widgets.length;
            widgets.splice(at, 0, widget);
            return { ...cell, widgets };
          }),
        };
      },
      `Widget ekle: ${type}`,
    ),

  removeWidget: (_rowId, _cellId, widgetId) =>
    withHistory(
      set,
      get,
      (state) => ({
        dirty: true,
        selection:
          state.selection?.kind === "widget" &&
          state.selection.widgetId === widgetId
            ? null
            : state.selection,
        rows: removeWidgetInTree(state.rows, widgetId),
      }),
      "Widget sil",
    ),

  updateWidget: (_rowId, _cellId, widgetId, patch) =>
    withHistory(
      set,
      get,
      (state) => ({
        dirty: true,
        rows: patchWidgetInTree(state.rows, widgetId, patch),
      }),
      "Widget düzenle",
      `widget:${widgetId}`,
    ),

  deleteSelection: () => {
    const state = get();
    const sel = state.selection;
    if (!sel) return false;
    if (sel.kind === "widget") {
      get().removeWidget(sel.rowId, sel.cellId, sel.widgetId);
      return true;
    }
    if (sel.kind === "row") {
      const nested = findRowDeep(state.rows, sel.rowId);
      if (nested?.hostWidgetId) {
        get().removeNestedRow(sel.rowId);
      } else {
        get().removeRow(sel.rowId);
      }
      return true;
    }
    // cell / area — yapısal silme yok; seçimi temizle
    set({ selection: null });
    return true;
  },

  addNestedRow: (hostRowId, hostCellId, hostWidgetId) =>
    withHistory(
      set,
      get,
      (state) => {
        const loc = findWidgetDeep(state.rows, hostWidgetId);
        if (!loc) return state;
        const nested = emptyNestedRow();
        return {
          dirty: true,
          selection: {
            kind: "row",
            rowId: nested.id,
          },
          rows: updateHostNestedRows(
            state.rows,
            hostRowId,
            hostCellId,
            hostWidgetId,
            (current) => [...current, nested],
          ),
        };
      },
      "İç satır ekle",
    ),

  removeNestedRow: (nestedRowId) =>
    withHistory(
      set,
      get,
      (state) => ({
        dirty: true,
        selection:
          state.selection &&
          "rowId" in state.selection &&
          state.selection.rowId === nestedRowId
            ? null
            : state.selection,
        rows: removeRowInTree(state.rows, nestedRowId),
      }),
      "İç satır sil",
    ),

  reorderWidgets: (rowId, cellId, orderedIds) =>
    withHistory(
      set,
      get,
      (state) => ({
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
      }),
      "Widget sırala",
    ),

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

    clearCoalesce();
    set({
      rows: next,
      dirty: true,
      past: pushHistory(state.past, state.rows, "Widget taşı"),
      future: [],
      selection: {
        kind: "widget",
        rowId: to.rowId,
        cellId: to.cellId,
        widgetId: from.widgetId,
      },
    });
  },

  undo: () => {
    get().undoTo(1);
  },

  undoTo: (steps) => {
    const state = get();
    const n = Math.min(Math.max(1, Math.floor(steps)), state.past.length);
    if (n <= 0 || state.past.length === 0) return;
    clearCoalesce();
    let rows = state.rows;
    let past = state.past;
    let future = state.future;
    for (let i = 0; i < n; i++) {
      const previous = past[past.length - 1]!;
      future = [
        { label: previous.label, rows: cloneRows(rows), at: Date.now() },
        ...future,
      ].slice(0, MAX_HISTORY);
      rows = previous.rows;
      past = past.slice(0, -1);
    }
    set({ rows, past, future, dirty: true });
  },

  redo: () => {
    const state = get();
    if (state.future.length === 0) return;
    clearCoalesce();
    const next = state.future[0]!;
    set({
      rows: next.rows,
      future: state.future.slice(1),
      past: pushHistory(state.past, state.rows, next.label),
      dirty: true,
    });
  },

  copyStructure: () => {
    const state = get();
    const payload = extractStructure(state.rows, state.selection);
    // Website Edit: kopyala yalnız satır / widget (hücre/area OUT)
    if (!payload || payload.kind === "cell") return false;
    set({ structureClipboard: payload });
    return true;
  },

  pasteStructure: () => {
    const state = get();
    if (!state.structureClipboard) return false;
    const result = pasteStructureBelow(
      state.rows,
      state.selection,
      state.structureClipboard,
    );
    if (!result) return false;
    clearCoalesce();
    set({
      rows: result.rows,
      selection: result.selection,
      dirty: true,
      past: pushHistory(state.past, state.rows, "Yapıştır"),
      future: [],
    });
    return true;
  },

  duplicateStructure: () => {
    const state = get();
    const payload = extractStructure(state.rows, state.selection);
    if (!payload || payload.kind === "cell") return false;
    const result = pasteStructureBelow(state.rows, state.selection, payload);
    if (!result) return false;
    clearCoalesce();
    set({
      structureClipboard: payload,
      rows: result.rows,
      selection: result.selection,
      dirty: true,
      past: pushHistory(state.past, state.rows, "Çoğalt"),
      future: [],
    });
    return true;
  },

  moveRow: (rowId, delta) => {
    const state = get();
    const next = moveRootRow(state.rows, rowId, delta);
    if (!next) return false;
    clearCoalesce();
    set({
      rows: next,
      dirty: true,
      past: pushHistory(
        state.past,
        state.rows,
        delta < 0 ? "Satır yukarı" : "Satır aşağı",
      ),
      future: [],
    });
    return true;
  },

  moveWidgetById: (widgetId, delta) => {
    const state = get();
    const next = moveWidgetRelative(state.rows, widgetId, delta);
    if (!next) return false;
    clearCoalesce();
    set({
      rows: next,
      dirty: true,
      past: pushHistory(
        state.past,
        state.rows,
        delta < 0 ? "Widget yukarı" : "Widget aşağı",
      ),
      future: [],
    });
    return true;
  },

  canMoveRow: (rowId, delta) => canMoveRootRow(get().rows, rowId, delta),

  canMoveWidgetById: (widgetId, delta) =>
    canMoveWidgetRelative(get().rows, widgetId, delta),
}));

/** Admin API’den draft hydrate; başarısızsa yerel demo satırlar (Save ≠ Publish). */
export async function bootstrapCanvas(pageId: string): Promise<void> {
  const store = useCanvasStore.getState();
  store.setPageId(pageId);

  if (!pageId) {
    store.applyServerDraft({
      title: "Demo",
      slug: "demo",
      rows: demoRows("demo"),
      latestRevisionNumber: 0,
      hasUnpublishedChanges: false,
    });
    return;
  }

  try {
    const page = await fetchPageDraft(pageId);
    useCanvasStore.getState().applyServerDraft({
      title: page.title,
      slug: page.slug,
      rows: page.draftRows ?? [],
      latestRevisionNumber: page.latestRevisionNumber,
      hasUnpublishedChanges: page.hasUnpublishedChanges,
      updatedAtUtc: page.updatedAtUtc,
    });
  } catch (error) {
    const message =
      error instanceof Error ? error.message : "Taslak yüklenemedi";
    useCanvasStore.setState({
      hydrated: true,
      hydrateError: message,
    });
    useCanvasStore.getState().loadRows(demoRows(pageId));
    useCanvasStore.setState({
      title: `Sayfa ${pageId}`,
      slug: pageId,
      dirty: false,
    });
  }
}
