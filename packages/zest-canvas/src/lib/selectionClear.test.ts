/** @vitest-environment happy-dom */

import { afterEach, describe, expect, it } from "vitest";
import { clickTargetClearsSelection } from "./selectionClear";

describe("clickTargetClearsSelection (F3 / properties offcanvas)", () => {
  afterEach(() => {
    document.body.innerHTML = "";
  });

  function mountStudioChrome() {
    document.body.innerHTML = `
      <div class="zc-root zc-root--studio">
        <div class="zc-studio-shell">
          <div class="zc-studio-top"><div class="zc-toolbar"><button id="save">Kaydet</button></div></div>
          <nav class="zc-studio-breadcrumb"><span id="crumb">Main</span></nav>
          <div class="zc-studio-panels">
            <section data-panel="palette"><button id="palette-btn">Yapı</button></section>
            <section data-panel="canvas">
              <div class="zc-device-frame" id="frame">
                <div class="zc-board" id="board">
                  <div class="zc-row" id="row">satır</div>
                </div>
              </div>
            </section>
            <section data-panel="properties">
              <aside class="zc-properties-rail has-selection">
                <div class="zc-properties-rail-panel">
                  <label class="zc-field"><span>Başlık</span><input id="prop" value="x" /></label>
                  <button id="prop-btn" type="button">Hizala</button>
                </div>
              </aside>
            </section>
          </div>
        </div>
      </div>`;
  }

  it("properties alan / buton tık → seçim temizlenmez", () => {
    mountStudioChrome();
    expect(clickTargetClearsSelection(document.getElementById("prop"))).toBe(
      false,
    );
    expect(
      clickTargetClearsSelection(document.getElementById("prop-btn")),
    ).toBe(false);
  });

  it("palette / toolbar / breadcrumb tık → seçim temizlenmez", () => {
    mountStudioChrome();
    expect(
      clickTargetClearsSelection(document.getElementById("palette-btn")),
    ).toBe(false);
    expect(clickTargetClearsSelection(document.getElementById("save"))).toBe(
      false,
    );
    expect(clickTargetClearsSelection(document.getElementById("crumb"))).toBe(
      false,
    );
  });

  it("board boş tık → seçim temizlenir (F3)", () => {
    mountStudioChrome();
    expect(clickTargetClearsSelection(document.getElementById("board"))).toBe(
      true,
    );
    expect(clickTargetClearsSelection(document.getElementById("frame"))).toBe(
      true,
    );
  });

  it("fallback drawer içi tık → seçim temizlenmez", () => {
    document.body.innerHTML = `
      <div class="zc-root zc-root--fallback">
        <div class="zc-body is-drawer-open">
          <div class="zc-device-frame"><div class="zc-board" id="board"></div></div>
          <aside class="zc-drawer is-open">
            <div class="zc-drawer-panel">
              <input id="drawer-field" />
            </div>
          </aside>
        </div>
      </div>`;
    expect(
      clickTargetClearsSelection(document.getElementById("drawer-field")),
    ).toBe(false);
    expect(clickTargetClearsSelection(document.getElementById("board"))).toBe(
      true,
    );
  });
});
