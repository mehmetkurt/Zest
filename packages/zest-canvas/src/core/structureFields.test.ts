import { describe, expect, it } from "vitest";
import {
  CELL_STRUCTURE_FIELDS,
  ROW_STRUCTURE_FIELDS,
  areaStructureFields,
} from "./structureFields";

describe("structureFields (B4 Area inspect)", () => {
  it("mirrors row/cell/area structure keys", () => {
    expect(ROW_STRUCTURE_FIELDS.some((f) => f.key === "gap")).toBe(true);
    expect(CELL_STRUCTURE_FIELDS.some((f) => f.key === "span")).toBe(true);
    const area = areaStructureFields("pane");
    expect(area[0]?.key).toBe("area");
    expect(area[0]?.hint).toContain("pane");
  });
});
