/** A6 — List/repeater parse + serialize (widget *Json string uyumu). */

export type ListRepeaterItem = Record<string, unknown>;

export type ParsedListValue = {
  items: ListRepeaterItem[];
  /** true → yazarken JSON string (itemsJson / productsJson) */
  asString: boolean;
  /** Ham değer parse edilemedi */
  invalid: boolean;
  rawText: string;
};

function isPlainObject(value: unknown): value is ListRepeaterItem {
  return value != null && typeof value === "object" && !Array.isArray(value);
}

function coerceItems(arr: unknown[]): ListRepeaterItem[] {
  return arr.map((el) => {
    if (isPlainObject(el)) return { ...el };
    if (typeof el === "string" || typeof el === "number" || typeof el === "boolean") {
      return { value: el };
    }
    return {};
  });
}

/** Config alanından dizi çıkar — string JSON veya array. */
export function parseListValue(raw: unknown): ParsedListValue {
  if (raw == null || raw === "") {
    return { items: [], asString: true, invalid: false, rawText: "[]" };
  }

  if (Array.isArray(raw)) {
    return {
      items: coerceItems(raw),
      asString: false,
      invalid: false,
      rawText: JSON.stringify(raw, null, 2),
    };
  }

  if (typeof raw === "string") {
    const trimmed = raw.trim();
    if (!trimmed) {
      return { items: [], asString: true, invalid: false, rawText: "[]" };
    }
    try {
      const parsed = JSON.parse(trimmed) as unknown;
      if (Array.isArray(parsed)) {
        return {
          items: coerceItems(parsed),
          asString: true,
          invalid: false,
          rawText: raw,
        };
      }
      return {
        items: [],
        asString: true,
        invalid: true,
        rawText: raw,
      };
    } catch {
      return {
        items: [],
        asString: true,
        invalid: true,
        rawText: raw,
      };
    }
  }

  return {
    items: [],
    asString: true,
    invalid: true,
    rawText: String(raw),
  };
}

/** Alan adına göre string mi dizi mi yazılacağını belirle. */
export function shouldStoreListAsString(
  fieldKey: string,
  parsed: ParsedListValue,
): boolean {
  if (fieldKey.endsWith("Json") || fieldKey.endsWith("JSON")) return true;
  return parsed.asString;
}

export function serializeListValue(
  items: ListRepeaterItem[],
  asString: boolean,
): unknown {
  return asString ? JSON.stringify(items, null, 2) : items;
}

/** Tüm öğelerden birleşik anahtar sırası. */
export function collectItemKeys(items: ListRepeaterItem[]): string[] {
  const keys: string[] = [];
  const seen = new Set<string>();
  for (const item of items) {
    for (const key of Object.keys(item)) {
      if (seen.has(key)) continue;
      seen.add(key);
      keys.push(key);
    }
  }
  return keys;
}

/** Yeni satır şablonu — mevcut anahtarlardan / boş. */
export function createEmptyItem(keys: string[]): ListRepeaterItem {
  if (keys.length === 0) {
    return { value: "" };
  }
  const item: ListRepeaterItem = {};
  for (const key of keys) {
    item[key] = key === "showPrice" || key.startsWith("show") ? false : "";
  }
  return item;
}

export function moveItem<T>(list: T[], from: number, to: number): T[] {
  if (
    from < 0 ||
    to < 0 ||
    from >= list.length ||
    to >= list.length ||
    from === to
  ) {
    return list;
  }
  const next = [...list];
  const [row] = next.splice(from, 1);
  next.splice(to, 0, row!);
  return next;
}

export function isBooleanishKey(key: string, sample: unknown): boolean {
  if (typeof sample === "boolean") return true;
  const k = key.toLowerCase();
  return k.startsWith("show") || k.startsWith("is") || k.startsWith("has");
}

export function isMultilineKey(key: string): boolean {
  const k = key.toLowerCase();
  return (
    k.includes("answer") ||
    k.includes("quote") ||
    k.includes("summary") ||
    k.includes("body") ||
    k.includes("description")
  );
}
