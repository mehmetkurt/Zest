import { readFileSync } from "node:fs";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { describe, expect, it } from "vitest";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "../..");

describe("C6 browser baseline (docs + build)", () => {
  it("package.json browserslist includes Chrome/FF/Safari/iOS", () => {
    const pkg = JSON.parse(
      readFileSync(resolve(root, "package.json"), "utf8"),
    ) as { browserslist: string[] };
    const bl = pkg.browserslist.join("\n");
    expect(bl).toMatch(/Chrome/i);
    expect(bl).toMatch(/Firefox/i);
    expect(bl).toMatch(/Safari/i);
    expect(bl).toMatch(/iOS/i);
  });

  it("vite build.target covers chrome/firefox/safari", () => {
    const vite = readFileSync(resolve(root, "vite.config.ts"), "utf8");
    expect(vite).toContain("chrome109");
    expect(vite).toContain("firefox115");
    expect(vite).toContain("safari16");
  });

  it("dnd sensors export Pointer+Touch+Keyboard", () => {
    const sensors = readFileSync(resolve(root, "src/dnd/sensors.ts"), "utf8");
    expect(sensors).toContain("PointerSensor");
    expect(sensors).toContain("TouchSensor");
    expect(sensors).toContain("KeyboardSensor");
  });

  it("smoke harness files exist", () => {
    const smoke = readFileSync(resolve(root, "smoke/c6.smoke.spec.ts"), "utf8");
    expect(smoke).toContain("C6 drawer smoke");
    expect(smoke).toContain("C6 DnD smoke");
    const pw = readFileSync(resolve(root, "playwright.config.ts"), "utf8");
    expect(pw).toContain("chromium");
    expect(pw).toContain("firefox");
    expect(pw).toContain("webkit");
    expect(pw).toContain("ios-safari");
  });
});
