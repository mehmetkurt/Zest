import { createId } from "./ids";
import type { CanvasCell, CanvasRow, CanvasWidget } from "../types/canvas";
import type { Selection } from "../types/selection";

export type StructureClipboardPayload =
  | { kind: "row"; row: CanvasRow }
  | { kind: "cell"; cell: CanvasCell }
  | { kind: "widget"; widget: CanvasWidget };

export function rematerializeWidget(widget: CanvasWidget): CanvasWidget {
  return {
    ...structuredClone(widget),
    id: createId("wgt"),
    nestedRows: widget.nestedRows?.map(rematerializeRow) ?? null,
  };
}

export function rematerializeCell(cell: CanvasCell): CanvasCell {
  return {
    ...structuredClone(cell),
    id: createId("cell"),
    widgets: cell.widgets.map(rematerializeWidget),
  };
}

export function rematerializeRow(row: CanvasRow): CanvasRow {
  return {
    ...structuredClone(row),
    id: createId("row"),
    cells: row.cells.map(rematerializeCell),
  };
}

export function extractStructure(
  rows: CanvasRow[],
  selection: Selection,
): StructureClipboardPayload | null {
  if (!selection || selection.kind === "area") return null;

  if (selection.kind === "row") {
    const row = rows.find((r) => r.id === selection.rowId);
    return row ? { kind: "row", row: structuredClone(row) } : null;
  }

  if (selection.kind === "cell") {
    const row = rows.find((r) => r.id === selection.rowId);
    const cell = row?.cells.find((c) => c.id === selection.cellId);
    return cell ? { kind: "cell", cell: structuredClone(cell) } : null;
  }

  const row = rows.find((r) => r.id === selection.rowId);
  const cell = row?.cells.find((c) => c.id === selection.cellId);
  const widget = cell?.widgets.find((w) => w.id === selection.widgetId);
  return widget ? { kind: "widget", widget: structuredClone(widget) } : null;
}

/** Panodaki yapıyı seçimin hemen altına yerleştirir; yeni selection döner. */
export function pasteStructureBelow(
  rows: CanvasRow[],
  selection: Selection,
  payload: StructureClipboardPayload,
): { rows: CanvasRow[]; selection: Selection } | null {
  const anchor =
    selection && selection.kind !== "area" ? selection : inferAnchor(rows);
  if (!anchor || anchor.kind === "area") {
    // boş board / Area seçimi — row paste
    if (payload.kind !== "row") return null;
    const row = rematerializeRow(payload.row);
    return { rows: [row], selection: { kind: "row", rowId: row.id } };
  }

  if (payload.kind === "row") {
    const row = rematerializeRow(payload.row);
    const idx = rows.findIndex((r) => r.id === anchor.rowId);
    const at = idx >= 0 ? idx + 1 : rows.length;
    const next = [...rows];
    next.splice(at, 0, row);
    return { rows: next, selection: { kind: "row", rowId: row.id } };
  }

  if (payload.kind === "cell") {
    // Tek hücre satırı olarak altına ekle (canvas Composer A)
    const cell = rematerializeCell(payload.cell);
    const row: CanvasRow = { id: createId("row"), cells: [cell] };
    const idx = rows.findIndex((r) => r.id === anchor.rowId);
    const at = idx >= 0 ? idx + 1 : rows.length;
    const next = [...rows];
    next.splice(at, 0, row);
    return {
      rows: next,
      selection: { kind: "cell", rowId: row.id, cellId: cell.id },
    };
  }

  // widget
  const widget = rematerializeWidget(payload.widget);
  const targetRowId = anchor.rowId;
  const targetCellId =
    "cellId" in anchor && anchor.cellId
      ? anchor.cellId
      : rows.find((r) => r.id === targetRowId)?.cells[0]?.id;
  if (!targetCellId) return null;

  let insertAt = -1;
  if (anchor.kind === "widget") {
    const cell = rows
      .find((r) => r.id === targetRowId)
      ?.cells.find((c) => c.id === targetCellId);
    const wi = cell?.widgets.findIndex((w) => w.id === anchor.widgetId) ?? -1;
    insertAt = wi >= 0 ? wi + 1 : -1;
  }

  const next = rows.map((row) => {
    if (row.id !== targetRowId) return row;
    return {
      ...row,
      cells: row.cells.map((cell) => {
        if (cell.id !== targetCellId) return cell;
        const widgets = [...cell.widgets];
        const at = insertAt >= 0 ? insertAt : widgets.length;
        widgets.splice(at, 0, widget);
        return { ...cell, widgets };
      }),
    };
  });

  return {
    rows: next,
    selection: {
      kind: "widget",
      rowId: targetRowId,
      cellId: targetCellId,
      widgetId: widget.id,
    },
  };
}

function inferAnchor(rows: CanvasRow[]): Selection {
  const last = rows[rows.length - 1];
  if (!last) return null;
  return { kind: "row", rowId: last.id };
}
