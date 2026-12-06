import { beforeEach, describe, expect, it } from "vitest";
import { registerBuiltinWidgets } from "../widgets/builtins";
import { useCanvasStore } from "./canvasStore";

describe("inline edit history coalesce", () => {
  beforeEach(() => {
    registerBuiltinWidgets();
    useCanvasStore.setState({
      pageId: "p1",
      title: "T",
      slug: "t",
      rows: [],
      selection: null,
      dirty: false,
      hydrated: true,
      past: [],
      future: [],
      previewDevice: "desktop",
      structureClipboard: null,
      activeArea: "content",
    });
  });

  it("coalesces rapid config patches into one undo step", () => {
    useCanvasStore.getState().addRow();
    const rowId = useCanvasStore.getState().rows[0]!.id;
    const cellId = useCanvasStore.getState().rows[0]!.cells[0]!.id;
    useCanvasStore.getState().addWidget(rowId, cellId, "heading");
    const widgetId =
      useCanvasStore.getState().rows[0]!.cells[0]!.widgets[0]!.id;
    const pastBefore = useCanvasStore.getState().past.length;

    useCanvasStore.getState().updateWidget(rowId, cellId, widgetId, {
      configJson: JSON.stringify({ text: "A" }),
    });
    useCanvasStore.getState().updateWidget(rowId, cellId, widgetId, {
      configJson: JSON.stringify({ text: "Ab" }),
    });
    useCanvasStore.getState().updateWidget(rowId, cellId, widgetId, {
      configJson: JSON.stringify({ text: "Abc" }),
    });

    expect(useCanvasStore.getState().past.length).toBe(pastBefore + 1);
    expect(useCanvasStore.getState().past.at(-1)!.label).toBe("Widget düzenle");
    expect(
      JSON.parse(
        useCanvasStore.getState().rows[0]!.cells[0]!.widgets[0]!.configJson!,
      ).text,
    ).toBe("Abc");

    useCanvasStore.getState().undo();
    expect(
      JSON.parse(
        useCanvasStore.getState().rows[0]!.cells[0]!.widgets[0]!.configJson!,
      ).text,
    ).not.toBe("Abc");
  });
});
