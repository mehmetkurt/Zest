import { describe, expect, it } from "vitest";
import type { CanvasRow } from "../types/canvas";
import {
  cellChromeStyle,
  cellStructureConfig,
  rowChromeStyle,
  rowGridStyle,
  rowStructureConfig,
} from "./structureStyle";

function sampleRow(overrides: Partial<CanvasRow> = {}): CanvasRow {
  return {
    id: "r1",
    cells: [
      { id: "c1", span: 6, widgets: [] },
      { id: "c2", span: 6, widgets: [], align: "center" },
    ],
    gap: "lg",
    padding: "sm",
    background: "#eef2ea",
    align: "center",
    visibility: "hidden",
    ...overrides,
  };
}

describe("structureStyle", () => {
  it("maps row chrome background/padding/visibility", () => {
    const style = rowChromeStyle(sampleRow());
    expect(style.background).toBe("#eef2ea");
    expect(style.paddingBlock).toBe("0.75rem");
    expect(style.opacity).toBe(0.45);
  });

  it("maps row grid gap + align + span fr", () => {
    const style = rowGridStyle(sampleRow());
    expect(style.gap).toBe("1.75rem");
    expect(style.justifyItems).toBe("center");
    expect(style.gridTemplateColumns).toContain("6fr");
  });

  it("exports structure configs for properties rail", () => {
    const row = sampleRow();
    expect(rowStructureConfig(row).padding).toBe("sm");
    expect(cellStructureConfig(row.cells[1]!).align).toBe("center");
    expect(cellChromeStyle(row.cells[1]!).textAlign).toBe("center");
  });
});
