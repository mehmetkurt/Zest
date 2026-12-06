import { describe, expect, it } from "vitest";
import {
  applySpansToRow,
  clampSpan,
  equalSpans,
  matchingPresetId,
  normalizeSpans,
  resizeAdjacent,
} from "./columnResize";
import type { CanvasRow } from "../types/canvas";

describe("columnResize", () => {
  it("clampSpan bounds 1–12", () => {
    expect(clampSpan(0)).toBe(1);
    expect(clampSpan(99)).toBe(12);
    expect(clampSpan(6.4)).toBe(6);
    expect(clampSpan(NaN)).toBe(1);
  });

  it("normalizeSpans falls back to [12]", () => {
    expect(normalizeSpans([])).toEqual([12]);
    expect(normalizeSpans([0, 20])).toEqual([1, 12]);
  });

  it("resizeAdjacent keeps total and min 1", () => {
    expect(resizeAdjacent(6, 6, 100, 1200)).toEqual({ left: 7, right: 5 });
    expect(resizeAdjacent(6, 6, -100, 1200)).toEqual({ left: 5, right: 7 });
    expect(resizeAdjacent(2, 2, -500, 100)).toEqual({ left: 1, right: 3 });
    expect(resizeAdjacent(2, 2, 500, 100)).toEqual({ left: 3, right: 1 });
    expect(resizeAdjacent(6, 6, 10, 0)).toEqual({ left: 6, right: 6 });
  });

  it("equalSpans fills 12", () => {
    expect(equalSpans(2)).toEqual([6, 6]);
    expect(equalSpans(3)).toEqual([4, 4, 4]);
    expect(equalSpans(4)).toEqual([3, 3, 3, 3]);
    expect(equalSpans(1)).toEqual([12]);
  });

  it("matchingPresetId detects 6/6", () => {
    expect(
      matchingPresetId([
        { id: "a", span: 6, widgets: [] },
        { id: "b", span: 6, widgets: [] },
      ]),
    ).toBe("half");
    expect(
      matchingPresetId([{ id: "a", span: 5, widgets: [] }]),
    ).toBeNull();
  });

  it("applySpansToRow same count updates spans", () => {
    const row: CanvasRow = {
      id: "r1",
      cells: [
        { id: "c1", span: 6, widgets: [{ id: "w1", type: "heading" }] },
        { id: "c2", span: 6, widgets: [] },
      ],
    };
    const next = applySpansToRow(row, [4, 8]);
    expect(next.cells.map((c) => c.span)).toEqual([4, 8]);
    expect(next.cells[0]!.id).toBe("c1");
    expect(next.cells[0]!.widgets).toHaveLength(1);
  });

  it("applySpansToRow grows with empty cells", () => {
    const row: CanvasRow = {
      id: "r1",
      cells: [{ id: "c1", span: 12, widgets: [] }],
    };
    const next = applySpansToRow(row, [4, 4, 4]);
    expect(next.cells).toHaveLength(3);
    expect(next.cells.map((c) => c.span)).toEqual([4, 4, 4]);
    expect(next.cells[0]!.id).toBe("c1");
  });

  it("applySpansToRow shrink merges widgets into last kept", () => {
    const row: CanvasRow = {
      id: "r1",
      cells: [
        { id: "c1", span: 4, widgets: [{ id: "w1", type: "heading" }] },
        { id: "c2", span: 4, widgets: [{ id: "w2", type: "text" }] },
        { id: "c3", span: 4, widgets: [{ id: "w3", type: "image" }] },
      ],
    };
    const next = applySpansToRow(row, [6, 6]);
    expect(next.cells).toHaveLength(2);
    expect(next.cells[0]!.widgets.map((w) => w.id)).toEqual(["w1"]);
    expect(next.cells[1]!.widgets.map((w) => w.id)).toEqual(["w2", "w3"]);
  });
});
