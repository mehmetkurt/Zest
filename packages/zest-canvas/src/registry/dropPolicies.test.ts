import { describe, expect, it } from "vitest";
import { allowsArea, allowsParent, canDrop } from "./dropPolicies";
import type { WidgetDefinition } from "../widgets/types";

const base: WidgetDefinition = {
  type: "demo",
  label: "Demo",
  defaultConfig: {},
  fields: [],
  preview: () => "demo",
};

describe("dropPolicies", () => {
  it("unrestricted allows any area", () => {
    expect(allowsArea(base, "content")).toBe(true);
    expect(allowsArea(base, "header")).toBe(true);
  });

  it("respects allowInAreas", () => {
    const def = { ...base, allowInAreas: ["content"] };
    expect(allowsArea(def, "content")).toBe(true);
    expect(allowsArea(def, "header")).toBe(false);
  });

  it("canDrop combines area and parent", () => {
    const def = {
      ...base,
      allowInAreas: ["content"],
      allowedParents: ["*"],
    };
    expect(canDrop(def, "content", null)).toBe(true);
    expect(canDrop(def, "footer", "heading")).toBe(false);
    expect(allowsParent(def, "heading")).toBe(true);
  });
});
