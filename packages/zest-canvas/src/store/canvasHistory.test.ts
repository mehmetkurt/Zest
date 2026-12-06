import { beforeEach, describe, expect, it } from "vitest";
import { registerBuiltinWidgets } from "../widgets/builtins";
import { useCanvasStore } from "./canvasStore";

describe("canvas meaningful history", () => {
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

  it("records labeled undo entries for addRow / addWidget", () => {
    const store = useCanvasStore.getState();
    store.addRow();
    expect(useCanvasStore.getState().past).toHaveLength(1);
    expect(useCanvasStore.getState().past[0]!.label).toBe("Satır ekle");
    expect(useCanvasStore.getState().rows).toHaveLength(1);

    const rowId = useCanvasStore.getState().rows[0]!.id;
    const cellId = useCanvasStore.getState().rows[0]!.cells[0]!.id;
    useCanvasStore.getState().addWidget(rowId, cellId, "heading");
    expect(useCanvasStore.getState().past.at(-1)!.label).toMatch(/Widget ekle/);
    expect(useCanvasStore.getState().rows[0]!.cells[0]!.widgets).toHaveLength(1);

    useCanvasStore.getState().undo();
    expect(useCanvasStore.getState().rows[0]!.cells[0]!.widgets).toHaveLength(0);
    useCanvasStore.getState().undo();
    expect(useCanvasStore.getState().rows).toHaveLength(0);
  });

  it("undoTo jumps multiple labeled steps", () => {
    useCanvasStore.getState().addRow();
    useCanvasStore.getState().addRow();
    useCanvasStore.getState().addRow();
    expect(useCanvasStore.getState().rows).toHaveLength(3);
    useCanvasStore.getState().undoTo(2);
    expect(useCanvasStore.getState().rows).toHaveLength(1);
    expect(useCanvasStore.getState().past).toHaveLength(1);
  });

  it("switches preview device without touching history", () => {
    useCanvasStore.getState().setPreviewDevice("mobile");
    expect(useCanvasStore.getState().previewDevice).toBe("mobile");
    expect(useCanvasStore.getState().past).toHaveLength(0);
    useCanvasStore.getState().setPreviewDevice("tablet");
    expect(useCanvasStore.getState().previewDevice).toBe("tablet");
  });
});
