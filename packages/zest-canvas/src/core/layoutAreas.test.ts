import { describe, expect, it } from "vitest";
import {
  DEFAULT_LAYOUT_AREA,
  LAYOUT_AREAS,
  LAYOUT_AREA_LABELS,
  LAYOUT_AREA_SHORT,
  isLayoutArea,
  normalizeLayoutArea,
} from "./layoutAreas";

describe("layoutAreas (B2)", () => {
  it("lists Core placement areas", () => {
    expect(LAYOUT_AREAS).toEqual(["header", "content", "footer", "pane"]);
    expect(DEFAULT_LAYOUT_AREA).toBe("content");
  });

  it("normalizes unknown to content", () => {
    expect(normalizeLayoutArea("HEADER")).toBe("header");
    expect(normalizeLayoutArea("nope")).toBe("content");
    expect(isLayoutArea("pane")).toBe(true);
    expect(isLayoutArea("main")).toBe(false);
  });

  it("exposes header/main/footer short labels for switcher", () => {
    expect(LAYOUT_AREA_SHORT.content).toBe("main");
    expect(LAYOUT_AREA_SHORT.header).toBe("header");
    expect(LAYOUT_AREA_SHORT.footer).toBe("footer");
    expect(LAYOUT_AREA_LABELS.content).toContain("main");
  });
});
