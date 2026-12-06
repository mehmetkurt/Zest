import { createId } from "./ids";
import type { CanvasCell, CanvasRow, CanvasWidget } from "../types/canvas";

/** NestedRows temel UI — ağaç üzerinde hücre/widget bulma ve mutasyon. */

export type WidgetLocation = {
  widget: CanvasWidget;
  rowId: string;
  cellId: string;
  /** Üst widget (iç satırdaysa) */
  hostWidgetId?: string;
};

export function emptyNestedRow(): CanvasRow {
  return {
    id: createId("nrow"),
    cells: [
      {
        id: createId("ncell"),
        span: 12,
        widgets: [],
      },
    ],
  };
}

export function findWidgetDeep(
  rows: CanvasRow[],
  widgetId: string,
  hostWidgetId?: string,
): WidgetLocation | null {
  for (const row of rows) {
    for (const cell of row.cells) {
      for (const widget of cell.widgets) {
        if (widget.id === widgetId) {
          return {
            widget,
            rowId: row.id,
            cellId: cell.id,
            hostWidgetId,
          };
        }
        if (widget.nestedRows?.length) {
          const nested = findWidgetDeep(
            widget.nestedRows,
            widgetId,
            widget.id,
          );
          if (nested) return nested;
        }
      }
    }
  }
  return null;
}

export function findRowDeep(
  rows: CanvasRow[],
  rowId: string,
): { row: CanvasRow; hostWidgetId?: string; hostWidgetType?: string } | null {
  for (const row of rows) {
    if (row.id === rowId) return { row };
    for (const cell of row.cells) {
      for (const widget of cell.widgets) {
        if (!widget.nestedRows?.length) continue;
        if (widget.nestedRows.some((nr) => nr.id === rowId)) {
          return {
            row: widget.nestedRows.find((nr) => nr.id === rowId)!,
            hostWidgetId: widget.id,
            hostWidgetType: widget.type,
          };
        }
        const found = findRowDeep(widget.nestedRows, rowId);
        if (found) {
          return {
            row: found.row,
            hostWidgetId: found.hostWidgetId ?? widget.id,
            hostWidgetType: found.hostWidgetType ?? widget.type,
          };
        }
      }
    }
  }
  return null;
}

/** Nested satırın host widget tipi — drop policy parent. */
export function hostWidgetTypeForRow(
  rows: CanvasRow[],
  rowId: string,
): string | null {
  const found = findRowDeep(rows, rowId);
  if (!found?.hostWidgetType) {
    // Kök satır → cell root parent
    if (rows.some((r) => r.id === rowId)) return null;
    return null;
  }
  return found.hostWidgetType;
}

/** Hedef satırı ağaçta güncelle (kök veya nested). */
export function updateRowInTree(
  rows: CanvasRow[],
  rowId: string,
  update: (row: CanvasRow) => CanvasRow,
): CanvasRow[] {
  return rows.map((row) => {
    if (row.id === rowId) return update(row);
    return {
      ...row,
      cells: row.cells.map((cell) => ({
        ...cell,
        widgets: cell.widgets.map((widget) => ({
          ...widget,
          nestedRows: widget.nestedRows?.length
            ? updateRowInTree(widget.nestedRows, rowId, update)
            : widget.nestedRows,
        })),
      })),
    };
  });
}

/** Hedef hücreyi ağaçta güncelle (kök veya nested). */
export function updateCellInTree(
  rows: CanvasRow[],
  rowId: string,
  cellId: string,
  update: (cell: CanvasCell) => CanvasCell,
): CanvasRow[] {
  return rows.map((row) => {
    if (row.id === rowId) {
      return {
        ...row,
        cells: row.cells.map((cell) =>
          cell.id === cellId ? update(cell) : cell,
        ),
      };
    }
    return {
      ...row,
      cells: row.cells.map((cell) => ({
        ...cell,
        widgets: cell.widgets.map((widget) => ({
          ...widget,
          nestedRows: widget.nestedRows?.length
            ? updateCellInTree(widget.nestedRows, rowId, cellId, update)
            : widget.nestedRows,
        })),
      })),
    };
  });
}

/** Host widget’ın nestedRows’unu güncelle. */
export function updateHostNestedRows(
  rows: CanvasRow[],
  hostRowId: string,
  hostCellId: string,
  hostWidgetId: string,
  update: (nested: CanvasRow[]) => CanvasRow[],
): CanvasRow[] {
  return updateCellInTree(rows, hostRowId, hostCellId, (cell) => ({
    ...cell,
    widgets: cell.widgets.map((w) => {
      if (w.id !== hostWidgetId) return w;
      const current = w.nestedRows ?? [];
      const next = update(current);
      return {
        ...w,
        nestedRows: next.length > 0 ? next : null,
      };
    }),
  }));
}

export function removeRowInTree(
  rows: CanvasRow[],
  rowId: string,
): CanvasRow[] {
  const filtered = rows.filter((r) => r.id !== rowId);
  if (filtered.length !== rows.length) return filtered;

  return rows.map((row) => ({
    ...row,
    cells: row.cells.map((cell) => ({
      ...cell,
      widgets: cell.widgets.map((widget) => ({
        ...widget,
        nestedRows: widget.nestedRows?.length
          ? removeRowInTree(widget.nestedRows, rowId)
          : widget.nestedRows,
      })),
    })),
  }));
}

export function patchWidgetInTree(
  rows: CanvasRow[],
  widgetId: string,
  patch: Partial<Pick<CanvasWidget, "type" | "configJson" | "nestedRows">>,
): CanvasRow[] {
  return rows.map((row) => ({
    ...row,
    cells: row.cells.map((cell) => ({
      ...cell,
      widgets: cell.widgets.map((widget) => {
        if (widget.id === widgetId) {
          return { ...widget, ...patch };
        }
        if (!widget.nestedRows?.length) return widget;
        return {
          ...widget,
          nestedRows: patchWidgetInTree(widget.nestedRows, widgetId, patch),
        };
      }),
    })),
  }));
}

export function removeWidgetInTree(
  rows: CanvasRow[],
  widgetId: string,
): CanvasRow[] {
  return rows.map((row) => ({
    ...row,
    cells: row.cells.map((cell) => ({
      ...cell,
      widgets: cell.widgets
        .filter((w) => w.id !== widgetId)
        .map((widget) => ({
          ...widget,
          nestedRows: widget.nestedRows?.length
            ? removeWidgetInTree(widget.nestedRows, widgetId)
            : widget.nestedRows,
        })),
    })),
  }));
}
