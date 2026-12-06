import { describe, expect, it } from "vitest";
import type { CanvasRow } from "../types/canvas";
import {
  emptyNestedRow,
  findWidgetDeep,
  hostWidgetTypeForRow,
  patchWidgetInTree,
  removeRowInTree,
  removeWidgetInTree,
  updateHostNestedRows,
} from "./nestedRows";

function sampleTree(): CanvasRow[] {
  return [
    {
      id: "r1",
      cells: [
        {
          id: "c1",
          span: 12,
          widgets: [
            {
              id: "host",
              type: "callout",
              configJson: "{}",
              nestedRows: [
                {
                  id: "nr1",
                  cells: [
                    {
                      id: "nc1",
                      span: 12,
                      widgets: [
                        {
                          id: "child",
                          type: "text",
                          configJson: '{"text":"hi"}',
                        },
                      ],
                    },
                  ],
                },
              ],
            },
          ],
        },
      ],
    },
  ];
}

describe("nestedRows helpers", () => {
  it("findWidgetDeep finds nested child and host", () => {
    const loc = findWidgetDeep(sampleTree(), "child");
    expect(loc?.hostWidgetId).toBe("host");
    expect(loc?.rowId).toBe("nr1");
    expect(loc?.widget.type).toBe("text");
  });

  it("hostWidgetTypeForRow returns callout for nested row", () => {
    expect(hostWidgetTypeForRow(sampleTree(), "nr1")).toBe("callout");
    expect(hostWidgetTypeForRow(sampleTree(), "r1")).toBeNull();
  });

  it("updateHostNestedRows appends", () => {
    const next = updateHostNestedRows(
      sampleTree(),
      "r1",
      "c1",
      "host",
      (cur) => [...cur, emptyNestedRow()],
    );
    const host = findWidgetDeep(next, "host")!.widget;
    expect(host.nestedRows).toHaveLength(2);
  });

  it("removeWidgetInTree removes nested child", () => {
    const next = removeWidgetInTree(sampleTree(), "child");
    expect(findWidgetDeep(next, "child")).toBeNull();
    expect(findWidgetDeep(next, "host")).not.toBeNull();
  });

  it("removeRowInTree clears nested row", () => {
    const next = removeRowInTree(sampleTree(), "nr1");
    const host = findWidgetDeep(next, "host")!.widget;
    expect(host.nestedRows ?? []).toHaveLength(0);
  });

  it("patchWidgetInTree updates nested config", () => {
    const next = patchWidgetInTree(sampleTree(), "child", {
      configJson: '{"text":"bye"}',
    });
    expect(findWidgetDeep(next, "child")?.widget.configJson).toContain("bye");
  });
});
