import { describe, expect, it } from "vitest";
import { STUDIO_PANELS, isThreePanelLayout } from "./studioLayout";

describe("studioLayout (B3)", () => {
  it("defines three panels in order", () => {
    expect(STUDIO_PANELS).toEqual(["palette", "canvas", "properties"]);
  });

  it("recognizes three-panel data-layout", () => {
    expect(isThreePanelLayout("three-panel")).toBe(true);
    expect(isThreePanelLayout("fallback")).toBe(false);
  });
});
