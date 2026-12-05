import { describe, expect, it } from "vitest";
import type { CanvasRow } from "../types/canvas";
import {
  extractStructure,
  pasteStructureBelow,
  rematerializeRow,
  rematerializeWidget,
} from "./structureClipboard";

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
    {
      id: "row_b",
      cells: [
        {
          id: "cell_b",
          span: 6,
          widgets: [
            {
              id: "wgt_b",
              type: "text",
              configJson: JSON.stringify({ text: "Gövde" }),
            },
          ],
        },
      ],
    },
  ];
}

describe("rematerializeRow", () => {
  it("yeni id üretir ve iç ağacı kopyalar", () => {
    const src = sampleRows()[0]!;
    const copy = rematerializeRow(src);
    expect(copy.id).not.toBe(src.id);
    expect(copy.cells).toHaveLength(1);
    expect(copy.cells[0]!.id).not.toBe(src.cells[0]!.id);
    expect(copy.cells[0]!.widgets[0]!.id).not.toBe(src.cells[0]!.widgets[0]!.id);
    expect(copy.cells[0]!.widgets[0]!.type).toBe("heading");
    expect(copy.cells[0]!.widgets[0]!.configJson).toBe(src.cells[0]!.widgets[0]!.configJson);
  });
});

describe("extractStructure", () => {
  it("seçili row/cell/widget çıkarır", () => {
    const rows = sampleRows();
    expect(extractStructure(rows, { kind: "row", rowId: "row_a" })?.kind).toBe(
      "row",
    );
    expect(
      extractStructure(rows, {
        kind: "cell",
        rowId: "row_a",
        cellId: "cell_a",
      })?.kind,
    ).toBe("cell");
    expect(
      extractStructure(rows, {
        kind: "widget",
        rowId: "row_a",
        cellId: "cell_a",
        widgetId: "wgt_a",
      })?.kind,
    ).toBe("widget");
  });

  it("geçersiz seçimde null döner", () => {
    expect(
      extractStructure(sampleRows(), { kind: "row", rowId: "yok" }),
    ).toBeNull();
  });
});

describe("pasteStructureBelow", () => {
  it("row’u seçimin altına ekler", () => {
    const rows = sampleRows();
    const payload = extractStructure(rows, { kind: "row", rowId: "row_a" })!;
    const result = pasteStructureBelow(
      rows,
      { kind: "row", rowId: "row_a" },
      payload,
    );
    expect(result).not.toBeNull();
    expect(result!.rows).toHaveLength(3);
    expect(result!.rows[1]!.id).not.toBe("row_a");
    expect(result!.selection?.kind).toBe("row");
  });

  it("widget’ı hücrede seçimin altına ekler", () => {
    const rows = sampleRows();
    const payload = extractStructure(rows, {
      kind: "widget",
      rowId: "row_a",
      cellId: "cell_a",
      widgetId: "wgt_a",
    })!;
    const result = pasteStructureBelow(
      rows,
      {
        kind: "widget",
        rowId: "row_a",
        cellId: "cell_a",
        widgetId: "wgt_a",
      },
      payload,
    );
    expect(result).not.toBeNull();
    expect(result!.rows[0]!.cells[0]!.widgets).toHaveLength(2);
    expect(result!.selection?.kind).toBe("widget");
  });

  it("boş board’a yalnız row paste eder", () => {
    const row = rematerializeRow(sampleRows()[0]!);
    const result = pasteStructureBelow([], null, { kind: "row", row });
    expect(result).not.toBeNull();
    expect(result!.rows).toHaveLength(1);
  });

  it("boş board’a widget paste reddeder", () => {
    const widget = rematerializeWidget(sampleRows()[0]!.cells[0]!.widgets[0]!);
    expect(
      pasteStructureBelow([], null, { kind: "widget", widget }),
    ).toBeNull();
  });
});
