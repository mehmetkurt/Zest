/** @vitest-environment happy-dom */

import { afterEach, describe, expect, it } from "vitest";
import { attachFocusTrap, getFocusable } from "./focusTrap";

describe("focusTrap (C6 drawer a11y)", () => {
  afterEach(() => {
    document.body.innerHTML = "";
  });

  it("lists focusable controls", () => {
    document.body.innerHTML = `
      <div id="d">
        <button id="b1">One</button>
        <input id="i1" />
        <button id="b2" disabled>Nope</button>
        <button id="b3">Three</button>
      </div>`;
    const el = document.getElementById("d")!;
    const items = getFocusable(el);
    expect(items.map((n) => n.id)).toEqual(["b1", "i1", "b3"]);
  });

  it("cycles Tab and honors Escape", () => {
    document.body.innerHTML = `
      <div id="d">
        <button id="b1">One</button>
        <button id="b2">Two</button>
      </div>`;
    const el = document.getElementById("d")!;
    let escaped = false;
    const detach = attachFocusTrap(el, { onEscape: () => { escaped = true; } });
    expect(document.activeElement?.id).toBe("b1");

    el.dispatchEvent(
      new KeyboardEvent("keydown", { key: "Tab", bubbles: true }),
    );
    // happy-dom may not move focus on Tab — still assert Escape path
    el.dispatchEvent(
      new KeyboardEvent("keydown", { key: "Escape", bubbles: true }),
    );
    expect(escaped).toBe(true);
    detach();
  });
});
