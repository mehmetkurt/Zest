import { describe, expect, it } from "vitest";
import {
  collectItemKeys,
  createEmptyItem,
  moveItem,
  parseListValue,
  serializeListValue,
  shouldStoreListAsString,
} from "./listRepeater";

describe("parseListValue", () => {
  it("parses JSON string arrays asString", () => {
    const raw = `[{"question":"A","answer":"B"}]`;
    const parsed = parseListValue(raw);
    expect(parsed.invalid).toBe(false);
    expect(parsed.asString).toBe(true);
    expect(parsed.items).toEqual([{ question: "A", answer: "B" }]);
  });

  it("keeps native arrays asString=false", () => {
    const parsed = parseListValue([{ title: "X" }]);
    expect(parsed.asString).toBe(false);
    expect(parsed.items[0]?.title).toBe("X");
  });

  it("marks invalid JSON", () => {
    const parsed = parseListValue("[{broken");
    expect(parsed.invalid).toBe(true);
    expect(parsed.items).toEqual([]);
  });
});

describe("serialize + Json key", () => {
  it("stores *Json keys as string", () => {
    const parsed = parseListValue([{ a: 1 }]);
    expect(shouldStoreListAsString("itemsJson", parsed)).toBe(true);
    expect(serializeListValue([{ a: 1 }], true)).toContain('"a"');
  });

  it("moveItem reorders", () => {
    expect(moveItem(["a", "b", "c"], 0, 2)).toEqual(["b", "c", "a"]);
  });

  it("createEmptyItem uses keys", () => {
    expect(createEmptyItem(["question", "answer"])).toEqual({
      question: "",
      answer: "",
    });
    expect(createEmptyItem(["showPrice"]).showPrice).toBe(false);
  });

  it("collectItemKeys unions", () => {
    expect(
      collectItemKeys([{ a: 1 }, { a: 2, b: 3 }]),
    ).toEqual(["a", "b"]);
  });
});
