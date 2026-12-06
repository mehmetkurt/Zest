import { beforeEach, describe, expect, it } from "vitest";
import { useCanvasStore } from "./canvasStore";

describe("deleteSelection keyboard helper", () => {
  beforeEach(() => {
    useCanvasStore.setState({
      pageId: "p1",
      title: "T",
      slug: "t",
      dirty: false,
      hydrated: true,
      selection: null,
      past: [],
      future: [],
      rows: [
        {
          id: "r1",
          cells: [
            {
              id: "c1",
              span: 12,
              widgets: [
                {
                  id: "w1",
                  type: "heading",
                  configJson: JSON.stringify({ text: "A" }),
                },
              ],
            },
          ],
        },
        {
          id: "r2",
          cells: [{ id: "c2", span: 12, widgets: [] }],
        },
      ],
    });
  });

  it("deletes selected widget", () => {
    useCanvasStore.setState({
      selection: {
        kind: "widget",
        rowId: "r1",
        cellId: "c1",
        widgetId: "w1",
      },
    });
    expect(useCanvasStore.getState().deleteSelection()).toBe(true);
    expect(
      useCanvasStore.getState().rows[0]?.cells[0]?.widgets.length,
    ).toBe(0);
    expect(useCanvasStore.getState().selection).toBeNull();
  });

  it("deletes selected row", () => {
    useCanvasStore.setState({ selection: { kind: "row", rowId: "r2" } });
    expect(useCanvasStore.getState().deleteSelection()).toBe(true);
    expect(useCanvasStore.getState().rows.map((r) => r.id)).toEqual(["r1"]);
  });

  it("clears cell selection without removing cell", () => {
    useCanvasStore.setState({
      selection: { kind: "cell", rowId: "r1", cellId: "c1" },
    });
    expect(useCanvasStore.getState().deleteSelection()).toBe(true);
    expect(useCanvasStore.getState().selection).toBeNull();
    expect(useCanvasStore.getState().rows[0]?.cells[0]?.id).toBe("c1");
  });
});
