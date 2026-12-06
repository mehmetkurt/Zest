import { describe, expect, it } from "vitest";
import {
  isImmersiveStudio,
  isStudioMode,
  resolveStudioCloseUrl,
  resolveStudioMountMode,
} from "./studioMount";

describe("studioMount (B1)", () => {
  it("enables studio only for data-studio=1", () => {
    expect(resolveStudioMountMode("1")).toBe("studio");
    expect(isStudioMode("1")).toBe(true);
  });

  it("falls back for 0, empty, missing", () => {
    expect(resolveStudioMountMode("0")).toBe("fallback");
    expect(resolveStudioMountMode("")).toBe("fallback");
    expect(resolveStudioMountMode(undefined)).toBe("fallback");
    expect(resolveStudioMountMode(null)).toBe("fallback");
    expect(isStudioMode("0")).toBe(false);
  });
});

describe("studioMount immersive Close (in-context)", () => {
  it("detects immersive flag", () => {
    expect(isImmersiveStudio("1")).toBe(true);
    expect(isImmersiveStudio("0")).toBe(false);
    expect(isImmersiveStudio(undefined)).toBe(false);
  });

  it("resolves close URL with fallback to pages list when immersive", () => {
    expect(resolveStudioCloseUrl("/admin/pages", true)).toBe("/admin/pages");
    expect(resolveStudioCloseUrl("  /admin/studio  ", true)).toBe(
      "/admin/studio",
    );
    expect(resolveStudioCloseUrl(undefined, true)).toBe("/admin/pages");
    expect(resolveStudioCloseUrl(undefined, false)).toBeUndefined();
  });
});
