import { beforeEach, describe, expect, it } from "vitest";
import { useCanvasStore } from "./canvasStore";
import type { CanvasRow } from "../types/canvas";

function sampleRows(): CanvasRow[] {
  return [
    {
      id: "row_a",
      cells: [
        {
          id: "cell_a",
          span: 12,
          widgets: [
            {
              id: "wgt_a",
              type: "heading",
              configJson: JSON.stringify({ text: "Merhaba" }),
              nestedRows: null,
            },
          ],
        },
      ],
    },
  ];
}

describe("structure clipboard store (row/widget)", () => {
  beforeEach(() => {
    useCanvasStore.setState({
      pageId: "p1",
      title: "T",
      slug: "t",
      rows: sampleRows(),
      selection: null,
      dirty: false,
      hydrated: true,
      structureClipboard: null,
      past: [],
      future: [],
    });
  });

  it("satır kopyalar", () => {
    useCanvasStore.getState().select({ kind: "row", rowId: "row_a" });
    expect(useCanvasStore.getState().copyStructure()).toBe(true);
    expect(useCanvasStore.getState().structureClipboard?.kind).toBe("row");
  });

  it("widget kopyalar", () => {
    useCanvasStore.getState().select({
      kind: "widget",
      rowId: "row_a",
      cellId: "cell_a",
      widgetId: "wgt_a",
    });
    expect(useCanvasStore.getState().copyStructure()).toBe(true);
    expect(useCanvasStore.getState().structureClipboard?.kind).toBe("widget");
  });

  it("hücre / area kopyayı reddeder", () => {
    useCanvasStore.getState().select({
      kind: "cell",
      rowId: "row_a",
      cellId: "cell_a",
    });
    expect(useCanvasStore.getState().copyStructure()).toBe(false);

    useCanvasStore.getState().select({ kind: "area", area: "header" });
    expect(useCanvasStore.getState().copyStructure()).toBe(false);
  });

  it("yapıştırır ve dirty yapar", () => {
    useCanvasStore.getState().select({ kind: "row", rowId: "row_a" });
    expect(useCanvasStore.getState().copyStructure()).toBe(true);
    expect(useCanvasStore.getState().pasteStructure()).toBe(true);
    expect(useCanvasStore.getState().rows).toHaveLength(2);
    expect(useCanvasStore.getState().dirty).toBe(true);
  });
});
