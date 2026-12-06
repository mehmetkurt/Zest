import { beforeEach, describe, expect, it } from "vitest";
import { useCanvasStore } from "./canvasStore";

describe("column resize store", () => {
  beforeEach(() => {
    useCanvasStore.setState({
      pageId: "p1",
      title: "T",
      slug: "t",
      rows: [
        {
          id: "r1",
          cells: [
            { id: "c1", span: 6, widgets: [] },
            { id: "c2", span: 6, widgets: [] },
          ],
        },
      ],
      selection: { kind: "row", rowId: "r1" },
      dirty: false,
      past: [],
      future: [],
      hydrated: true,
    });
  });

  it("setRowCellSpans updates adjacent spans", () => {
    useCanvasStore.getState().setRowCellSpans("r1", [
      { cellId: "c1", span: 4 },
      { cellId: "c2", span: 8 },
    ]);
    const row = useCanvasStore.getState().rows[0]!;
    expect(row.cells.map((c) => c.span)).toEqual([4, 8]);
    expect(useCanvasStore.getState().dirty).toBe(true);
    expect(useCanvasStore.getState().past.length).toBe(1);
  });

  it("applyColumnPreset thirds reshapes to 3 cells", () => {
    const ok = useCanvasStore.getState().applyColumnPreset("r1", "thirds");
    expect(ok).toBe(true);
    const row = useCanvasStore.getState().rows[0]!;
    expect(row.cells.map((c) => c.span)).toEqual([4, 4, 4]);
    expect(row.cells).toHaveLength(3);
  });

  it("addCellToRow equalizes spans", () => {
    useCanvasStore.getState().addCellToRow("r1");
    const row = useCanvasStore.getState().rows[0]!;
    expect(row.cells).toHaveLength(3);
    expect(row.cells.map((c) => c.span)).toEqual([4, 4, 4]);
  });

  it("removeCellFromRow refuses non-empty cell", () => {
    useCanvasStore.setState({
      rows: [
        {
          id: "r1",
          cells: [
            {
              id: "c1",
              span: 6,
              widgets: [{ id: "w1", type: "heading" }],
            },
            { id: "c2", span: 6, widgets: [] },
          ],
        },
      ],
    });
    expect(useCanvasStore.getState().removeCellFromRow("r1", "c1")).toBe(
      false,
    );
    expect(useCanvasStore.getState().removeCellFromRow("r1", "c2")).toBe(true);
    expect(useCanvasStore.getState().rows[0]!.cells).toHaveLength(1);
    expect(useCanvasStore.getState().rows[0]!.cells[0]!.span).toBe(12);
  });
});
