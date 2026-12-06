import type { CanvasRow } from "../types/canvas";

/** Kök satırı yukarı/aşağı kaydır (−1 / +1). Nested satırlar dokunulmaz. */
export function moveRootRow(
  rows: CanvasRow[],
  rowId: string,
  delta: -1 | 1,
): CanvasRow[] | null {
  const index = rows.findIndex((r) => r.id === rowId);
  if (index < 0) return null;
  const target = index + delta;
  if (target < 0 || target >= rows.length) return null;
  const next = [...rows];
  const [row] = next.splice(index, 1);
  next.splice(target, 0, row!);
  return next;
}

/** Hücre içindeki widget’ı yukarı/aşağı kaydır (kök satırlar; nested ağaçta deep map). */
export function moveWidgetRelative(
  rows: CanvasRow[],
  widgetId: string,
  delta: -1 | 1,
): CanvasRow[] | null {
  let moved = false;

  const mapRows = (list: CanvasRow[]): CanvasRow[] =>
    list.map((row) => ({
      ...row,
      cells: row.cells.map((cell) => {
        const index = cell.widgets.findIndex((w) => w.id === widgetId);
        if (index >= 0) {
          const target = index + delta;
          if (target < 0 || target >= cell.widgets.length) {
            return cell;
          }
          const widgets = [...cell.widgets];
          const [widget] = widgets.splice(index, 1);
          widgets.splice(target, 0, widget!);
          moved = true;
          return { ...cell, widgets };
        }
        return {
          ...cell,
          widgets: cell.widgets.map((w) =>
            w.nestedRows?.length
              ? { ...w, nestedRows: mapRows(w.nestedRows) }
              : w,
          ),
        };
      }),
    }));

  const next = mapRows(rows);
  return moved ? next : null;
}

export function canMoveRootRow(
  rows: CanvasRow[],
  rowId: string,
  delta: -1 | 1,
): boolean {
  const index = rows.findIndex((r) => r.id === rowId);
  if (index < 0) return false;
  const target = index + delta;
  return target >= 0 && target < rows.length;
}

export function canMoveWidgetRelative(
  rows: CanvasRow[],
  widgetId: string,
  delta: -1 | 1,
): boolean {
  return moveWidgetRelative(rows, widgetId, delta) != null;
}
